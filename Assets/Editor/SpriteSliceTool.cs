using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ZaoMengSanGuo.EditorTools
{
    /// <summary>
    /// UI Sprite Sheet 自动切分工具。
    /// 菜单：Tools/造梦三国/UI图切分
    /// </summary>
    public static class SpriteSliceTool
    {
        [MenuItem("Tools/造梦三国/UI图切分")]
        public static void SliceSelected()
        {
            // 获取选中的纹理
            var textures = Selection.GetFiltered<Texture2D>(SelectionMode.Assets);
            if (textures.Length == 0)
            {
                // 没有选中纹理，尝试找 Assets/Art/Sprites/UI/ 下的所有PNG
                var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Sprites/UI" });
                if (guids.Length == 0)
                {
                    Debug.LogError("[SpriteSliceTool] 没有找到可切分的纹理！请先选中一张UI图。");
                    return;
                }
                textures = guids.Select(g => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            }

            foreach (var tex in textures)
            {
                string path = AssetDatabase.GetAssetPath(tex);
                Debug.Log($"[SpriteSliceTool] 正在处理: {path} ({tex.width}x{tex.height})");
                SliceTexture(path, tex.width, tex.height);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SpriteSliceTool] 切分完成！");
        }

        private static void SliceTexture(string path, int width, int height)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"[SpriteSliceTool] 无法获取 TextureImporter: {path}");
                return;
            }

            // 设置为 Sprite (Multiple)
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            // 先导入获取像素数据
            importer.SaveAndReimport();

            // 重新加载纹理获取像素
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null) return;

            // 读取像素进行自动检测
            var pixels = GetReadablePixels(tex, width, height);
            var sprites = DetectSpriteRects(pixels, width, height);

            if (sprites.Count == 0)
            {
                Debug.LogWarning($"[SpriteSliceTool] 未检测到可切分区域，尝试网格切分...");
                sprites = GridSlice(width, height, 128, 128);
            }

            // 应用切分数据
            var sheet = new SpriteMetaData[sprites.Count];
            for (int i = 0; i < sprites.Count; i++)
            {
                sheet[i] = new SpriteMetaData
                {
                    name = $"{tex.name}_{i:00}",
                    rect = sprites[i],
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                };
            }

            importer.spritesheet = sheet;
            importer.SaveAndReimport();

            Debug.Log($"[SpriteSliceTool] {path}: 切分出 {sprites.Count} 个 Sprite");
            foreach (var s in sheet)
                Debug.Log($"  - {s.name}: {s.rect}");
        }

        /// <summary>
        /// 获取可读像素数据
        /// </summary>
        private static Color32[] GetReadablePixels(Texture2D src, int width, int height)
        {
            // 创建 RenderTexture 读取不可读纹理
            var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(src, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;

            var readable = new Texture2D(width, height, TextureFormat.ARGB32, false);
            readable.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            readable.Apply();

            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);

            var pixels = readable.GetPixels32();
            UnityEngine.Object.DestroyImmediate(readable);
            return pixels;
        }

        /// <summary>
        /// 基于透明通道自动检测独立精灵区域
        /// </summary>
        private static List<Rect> DetectSpriteRects(Color32[] pixels, int width, int height)
        {
            // 1. 标记不透明像素
            var opaque = new bool[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                opaque[i] = pixels[i].a > 10;
            }

            // 2. 连通区域检测 (BFS flood fill)
            var visited = new bool[width * height];
            var rects = new List<Rect>();

            int idx(int x, int y) => y * width + x;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int i = idx(x, y);
                    if (visited[i] || !opaque[i]) continue;

                    // BFS 从这个点开始找连通区域
                    var queue = new Queue<Vector2Int>();
                    queue.Enqueue(new Vector2Int(x, y));
                    visited[i] = true;

                    int minX = x, maxX = x, minY = y, maxY = y;
                    int pixelCount = 0;

                    while (queue.Count > 0)
                    {
                        var p = queue.Dequeue();
                        pixelCount++;

                        minX = Math.Min(minX, p.x);
                        maxX = Math.Max(maxX, p.x);
                        minY = Math.Min(minY, p.y);
                        maxY = Math.Max(maxY, p.y);

                        // 检查4邻域
                        int[][] dirs = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
                        foreach (var d in dirs)
                        {
                            int nx = p.x + d[0], ny = p.y + d[1];
                            if (nx < 0 || nx >= width || ny < 0 || ny >= height) continue;
                            int ni = idx(nx, ny);
                            if (visited[ni] || !opaque[ni]) continue;
                            visited[ni] = true;
                            queue.Enqueue(new Vector2Int(nx, ny));
                        }
                    }

                    // 过滤太小的区域（噪点）
                    int w = maxX - minX + 1;
                    int h = maxY - minY + 1;
                    if (pixelCount > 100 && w >= 16 && h >= 16)
                    {
                        // Unity 的 Rect 原点在左下角，Y 轴向上
                        // Texture 像素的 Y 轴是向下的，需要翻转
                        var rect = new Rect(minX, height - maxY - 1, w, h);
                        rects.Add(rect);
                    }
                }
            }

            return rects;
        }

        /// <summary>
        /// 网格切分（fallback）
        /// </summary>
        private static List<Rect> GridSlice(int width, int height, int cellW, int cellH)
        {
            var rects = new List<Rect>();
            for (int y = 0; y < height; y += cellH)
            {
                for (int x = 0; x < width; x += cellW)
                {
                    int w = Math.Min(cellW, width - x);
                    int h = Math.Min(cellH, height - y);
                    rects.Add(new Rect(x, height - y - h, w, h));
                }
            }
            return rects;
        }
    }
}
