using UnityEngine;
using UnityEditor;

namespace ZaoMengSanGuo.EditorTools
{
    /// <summary>
    /// 玩家序列帧切分工具。
    /// 菜单：Tools/造梦三国/切分玩家序列帧
    /// </summary>
    public static class PlayerSpriteSliceTool
    {
        // 图片 1280x588，4行5列，每帧 256x147
        private const string TexturePath = "Assets/Art/Sprites/Player/序列帧1_k.png";
        private const int Columns = 5;
        private const int Rows = 4;
        private const int FrameWidth = 256;
        private const int FrameHeight = 147;

        [MenuItem("Tools/造梦三国/切分玩家序列帧")]
        public static void Slice()
        {
            var importer = AssetImporter.GetAtPath(TexturePath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"[PlayerSpriteSlice] 找不到图片: {TexturePath}");
                return;
            }

            // 设置为 Sprite (Multiple)
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            // 生成切分数据
            var sheet = new SpriteMetaData[Columns * Rows];
            int index = 0;

            // 动画名称
            string[] rowNames = { "Idle", "Attack1", "Attack2", "Attack3" };

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {
                    // Unity 的 Rect 原点在左下角，Y 轴向上
                    // 图片第0行在顶部，所以 Y 需要翻转
                    float x = col * FrameWidth;
                    float y = (Rows - 1 - row) * FrameHeight;

                    sheet[index] = new SpriteMetaData
                    {
                        name = $"{rowNames[row]}_{col}",
                        rect = new Rect(x, y, FrameWidth, FrameHeight),
                        alignment = (int)SpriteAlignment.BottomCenter,
                        pivot = new Vector2(0.5f, 0f),
                    };
                    index++;
                }
            }

            importer.spritesheet = sheet;
            importer.SaveAndReimport();

            Debug.Log($"[PlayerSpriteSlice] 切分完成！{Columns}x{Rows} = {Columns * Rows} 帧，每帧 {FrameWidth}x{FrameHeight}");
            Debug.Log("  Row 0: Idle_0~4 (待机)");
            Debug.Log("  Row 1: Attack1_0~4 (攻击1)");
            Debug.Log("  Row 2: Attack2_0~4 (攻击2)");
            Debug.Log("  Row 3: Attack3_0~4 (攻击3)");
            Debug.Log("  展开图片左侧 ▸ 可看到所有子帧，拖到场景即可创建动画");
        }
    }
}
