using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;

public class ConfigureSprites
{
    [MenuItem("Tools/Configure All Sprites")]
    public static void Run()
    {
        // Configure player sprite sheets (Multiple mode + auto-slice)
        string[] spriteSheets = {
            "Assets/Art/Sprites/Player/action_zhujue_1.png",
            "Assets/Art/Sprites/Player/action.png",
            "Assets/Art/Sprites/Player/action_2.png",
            "Assets/Art/Sprites/Player/action_and_effects.png",
        };

        // UI sheets
        string[] uiSheets = {
            "Assets/Art/Sprites/UI/战HUD.png",
            "Assets/Art/Sprites/UI/通用ui组件.png",
        };

        // Single sprites - backgrounds and tiles
        string[] singleSprites = {
            "Assets/Art/Sprites/Level1/远景图.png",
            "Assets/Art/Sprites/Level1/远景图2.png",
            "Assets/Art/Sprites/Level1/中景图.png",
            "Assets/Art/Sprites/Level1/近景图.png",
            "Assets/Art/Sprites/Level1/瓦片1.png",
            "Assets/Art/Sprites/Level1/瓦片2.png",
            "Assets/Art/Sprites/Level1/瓦片3.png",
            "Assets/Art/Sprites/Level1/瓦片4.png",
            "Assets/Art/Sprites/Level1/瓦片5.png",
        };

        int count = 0;

        // Configure and auto-slice sprite sheets
        foreach (string path in spriteSheets)
        {
            count += ConfigureAndSlice(path, 64) ? 1 : 0;
        }

        // Configure single sprites
        foreach (string path in singleSprites)
        {
            count += ConfigureSingle(path, 64) ? 1 : 0;
        }

        // Configure all _k.png files as single sprites
        string[] guids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets/Art/Sprites/Level1" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.EndsWith("_k.png"))
            {
                count += ConfigureSingle(path, 64) ? 1 : 0;
            }
        }

        // Configure background textures
        guids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets/Art/Textures/Backgrounds" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            count += ConfigureSingle(path, 100) ? 1 : 0;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConfigureSprites] Done. Configured " + count + " textures.");
    }

    static bool ConfigureAndSlice(string path, int ppu)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return false;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = ppu;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();

        // Auto-slice using Unity's internal API
        SliceAutomatic(path);
        return true;
    }

    static bool ConfigureSingle(string path, int ppu)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return false;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = ppu;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();
        return true;
    }

    static void SliceAutomatic(string path)
    {
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null) return;

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        // Use Unity's internal automatic sprite slicing
        Rect[] rects = UnityEditorInternal.InternalSpriteUtility.GenerateAutomaticSpriteRectangles(tex, 0, 4);

        if (rects != null && rects.Length > 0)
        {
            List<SpriteMetaData> metaData = new List<SpriteMetaData>();
            for (int i = 0; i < rects.Length; i++)
            {
                int row = (int)(rects[i].y / (tex.height / 9));
                int col = (int)(rects[i].x / (tex.width / 7));
                metaData.Add(new SpriteMetaData
                {
                    name = "sprite_" + row + "_" + col,
                    rect = rects[i],
                    pivot = new Vector2(0.5f, 0f),
                    alignment = 9,
                });
            }

            importer.spritesheet = metaData.ToArray();
            importer.SaveAndReimport();
            Debug.Log("[ConfigureSprites] Auto-sliced " + path + " -> " + metaData.Count + " sprites");
        }
    }

    [MenuItem("Tools/Slice Player Sprite Sheet")]
    public static void SlicePlayerSheet()
    {
        // Specifically slice the main player sprite sheet with grid
        SliceGrid("Assets/Art/Sprites/Player/action_zhujue_1.png", 7, 9);
        SliceGrid("Assets/Art/Sprites/Player/action.png", 6, 9);
        SliceGrid("Assets/Art/Sprites/Player/action_2.png", 6, 9);
        SliceGrid("Assets/Art/Sprites/Player/action_and_effects.png", 7, 13);
    }

    static void SliceGrid(string path, int cols, int rows)
    {
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null)
        {
            Debug.LogError("[ConfigureSprites] Could not load texture: " + path);
            return;
        }

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        int cellW = tex.width / cols;
        int cellH = tex.height / rows;

        List<SpriteMetaData> metaData = new List<SpriteMetaData>();

        // Action names for each row
        string[] actionNames = {
            "Idle", "Walk", "Run", "Jump", "Attack1", "Attack2", "Attack3", "Hit", "Die",
            "Fall", "Land", "HeavyAttack", "AirAttack"
        };

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                string actionName = (row < actionNames.Length) ? actionNames[row] : ("Action" + row);
                var smd = new SpriteMetaData
                {
                    name = actionName + "_" + col,
                    rect = new Rect(col * cellW, (rows - 1 - row) * cellH, cellW, cellH),
                    pivot = new Vector2(0.5f, 0f),
                    alignment = 9, // Custom pivot at bottom-center
                };
                metaData.Add(smd);
            }
        }

        importer.spritesheet = metaData.ToArray();
        importer.SaveAndReimport();
        Debug.Log("[ConfigureSprites] Grid-sliced " + path + " -> " + metaData.Count + " sprites (" + cols + "x" + rows + ")");
    }
}
