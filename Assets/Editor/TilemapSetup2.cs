using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ZaoMengSanGuo.Game;

public class TilemapSetup2
{
    [MenuItem("Tools/Setup Tilemap V2")]
    public static void Setup()
    {
        // === Step 1: Slice using ISpriteEditorDataProvider ===
        string[] sheetPaths = {
            "Assets/Art/Sprites/Level1/瓦片1_k.png",
            "Assets/Art/Sprites/Level1/瓦片2_k.png",
            "Assets/Art/Sprites/Level1/瓦片3_k.png",
            "Assets/Art/Sprites/Level1/瓦片4_k.png",
            "Assets/Art/Sprites/Level1/瓦片5_k.png",
        };

        int totalSliced = 0;
        foreach (string path in sheetPaths)
        {
            int count = SliceWithDataProvider(path);
            totalSliced += count;
        }
        Debug.Log("[TilemapSetup2] Total sprites sliced: " + totalSliced);

        // Refresh and wait
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // === Step 2: Create Tile assets ===
        if (!AssetDatabase.IsValidFolder("Assets/Art/Sprites/Level1/Tiles"))
            AssetDatabase.CreateFolder("Assets/Art/Sprites/Level1", "Tiles");

        List<TileBase> allTiles = new List<TileBase>();
        foreach (string path in sheetPaths)
        {
            var tiles = CreateTilesFromSheet(path);
            allTiles.AddRange(tiles);
        }
        Debug.Log("[TilemapSetup2] Created " + allTiles.Count + " tile assets.");

        // === Step 3: Create Tile Palette ===
        CreateTilePalette(allTiles);

        // === Step 4: Setup scene ===
        SetupTilemapInScene(allTiles);

        // === Step 5: Save ===
        var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);

        Debug.Log("[TilemapSetup2] ===== COMPLETE =====");
        Debug.Log("[TilemapSetup2] To paint tiles: Window > 2D > Tile Palette");
    }

    static int SliceWithDataProvider(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null)
        {
            Debug.LogWarning("[TilemapSetup2] Could not get importer: " + path);
            return 0;
        }

        // Set to Multiple mode
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = 64;
        importer.maxTextureSize = 4096;

        // Get texture dimensions
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null)
        {
            importer.SaveAndReimport();
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null) return 0;
        }

        // Generate automatic sprite rectangles
        Rect[] rects = UnityEditorInternal.InternalSpriteUtility.GenerateAutomaticSpriteRectangles(tex, 0, 8);

        if (rects == null || rects.Length == 0)
        {
            Debug.LogWarning("[TilemapSetup2] No rects generated for: " + path);
            return 0;
        }

        // Create SpriteMetaData array
        var metaData = new List<SpriteMetaData>();
        string sheetName = Path.GetFileNameWithoutExtension(path);

        int index = 0;
        foreach (Rect r in rects)
        {
            if (r.width < 16 || r.height < 16) continue;

            metaData.Add(new SpriteMetaData
            {
                name = sheetName + "_" + index,
                rect = r,
                alignment = (int)SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0f),
                border = new Vector4(0, 0, 0, 0),
            });
            index++;
        }

        if (metaData.Count == 0)
        {
            Debug.LogWarning("[TilemapSetup2] No valid sprite rects for: " + path);
            return 0;
        }

        // Set spritesheet metadata (deprecated but still functional)
        importer.spritesheet = metaData.ToArray();
        importer.SaveAndReimport();

        // Force reimport to ensure sprites are created
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        Debug.Log("[TilemapSetup2] Sliced " + path + " -> " + metaData.Count + " sprites");
        return metaData.Count;
    }

    static List<TileBase> CreateTilesFromSheet(string sheetPath)
    {
        List<TileBase> tiles = new List<TileBase>();

        // Load all sub-assets (sprites)
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(sheetPath);

        List<Sprite> sprites = new List<Sprite>();
        foreach (var asset in assets)
        {
            if (asset is Sprite s)
                sprites.Add(s);
        }

        if (sprites.Count == 0)
        {
            Debug.LogWarning("[TilemapSetup2] No sprites found in: " + sheetPath);
            return tiles;
        }

        // Sort sprites by position (top to bottom, left to right)
        sprites.Sort((a, b) =>
        {
            int rowA = Mathf.FloorToInt(a.rect.y / 64);
            int rowB = Mathf.FloorToInt(b.rect.y / 64);
            if (rowA != rowB) return rowB.CompareTo(rowA);
            return a.rect.x.CompareTo(b.rect.x);
        });

        string tilesFolder = "Assets/Art/Sprites/Level1/Tiles";

        for (int i = 0; i < sprites.Count; i++)
        {
            Sprite sprite = sprites[i];
            string tilePath = tilesFolder + "/" + sprite.name + ".asset";

            Tile existingTile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
            if (existingTile != null)
            {
                existingTile.sprite = sprite;
                existingTile.name = sprite.name;
                existingTile.colliderType = Tile.ColliderType.Sprite;
                EditorUtility.SetDirty(existingTile);
                tiles.Add(existingTile);
                continue;
            }

            Tile tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.name = sprite.name;
            tile.colliderType = Tile.ColliderType.Sprite;

            AssetDatabase.CreateAsset(tile, tilePath);
            tiles.Add(tile);
        }

        Debug.Log("[TilemapSetup2] Created " + tiles.Count + " tiles from " + sheetPath);
        return tiles;
    }

    static void CreateTilePalette(List<TileBase> tiles)
    {
        if (tiles.Count == 0)
        {
            Debug.LogWarning("[TilemapSetup2] No tiles to create palette with.");
            return;
        }

        string palettePath = "Assets/Art/Sprites/Level1/Tiles/TilePalette.prefab";

        GameObject paletteObj = new GameObject("TilePalette");
        Grid grid = paletteObj.AddComponent<Grid>();

        Tilemap paletteMap = new GameObject("Layer1").AddComponent<Tilemap>();
        paletteMap.transform.SetParent(paletteObj.transform, false);
        paletteMap.gameObject.AddComponent<TilemapRenderer>();

        int col = 0;
        int row = 0;
        int maxCols = 10;

        foreach (var tile in tiles)
        {
            paletteMap.SetTile(new Vector3Int(col, -row, 0), tile);
            col++;
            if (col >= maxCols)
            {
                col = 0;
                row++;
            }
        }

        bool success;
        PrefabUtility.SaveAsPrefabAsset(paletteObj, palettePath, out success);

        if (success)
            Debug.Log("[TilemapSetup2] Tile Palette saved: " + palettePath);
        else
            Debug.LogWarning("[TilemapSetup2] Failed to save Tile Palette");

        Object.DestroyImmediate(paletteObj);
    }

    static void SetupTilemapInScene(List<TileBase> tiles)
    {
        // Remove old Ground
        var oldGround = GameObject.Find("Ground");
        if (oldGround != null) Object.DestroyImmediate(oldGround);

        var oldGrid = GameObject.Find("Grid");
        if (oldGrid != null) Object.DestroyImmediate(oldGrid);

        // Find LevelRoot
        GameObject levelRoot = GameObject.Find("LevelRoot");
        if (levelRoot == null) levelRoot = new GameObject("LevelRoot");

        // Create Grid + Tilemap
        GameObject gridObj = new GameObject("Grid");
        gridObj.transform.SetParent(levelRoot.transform, false);
        Grid grid = gridObj.AddComponent<Grid>();
        grid.cellSize = new Vector3(1f, 1f, 1f);

        // Ground Tilemap (with collision)
        GameObject groundObj = new GameObject("Ground_Tilemap");
        groundObj.transform.SetParent(gridObj.transform, false);
        groundObj.layer = LayerMask.NameToLayer("Ground");

        Tilemap groundMap = groundObj.AddComponent<Tilemap>();
        TilemapRenderer groundR = groundObj.AddComponent<TilemapRenderer>();
        groundR.sortingOrder = 1;

        TilemapCollider2D groundCol = groundObj.AddComponent<TilemapCollider2D>();
        CompositeCollider2D composite = groundObj.AddComponent<CompositeCollider2D>();
        groundCol.usedByComposite = true;

        Rigidbody2D rb = groundObj.GetComponent<Rigidbody2D>();
        if (rb == null) rb = groundObj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        // Decor Tilemap (no collision)
        GameObject decorObj = new GameObject("Decor_Tilemap");
        decorObj.transform.SetParent(gridObj.transform, false);
        Tilemap decorMap = decorObj.AddComponent<Tilemap>();
        TilemapRenderer decorR = decorObj.AddComponent<TilemapRenderer>();
        decorR.sortingOrder = 2;

        // Paint basic ground using first available tiles
        if (tiles.Count > 0)
        {
            // Find a good ground tile (from 瓦片1_k, which has flat ground pieces)
            Tile groundTile = FindTile(tiles, "瓦片1_k_0") ?? FindTile(tiles, "瓦片1_k_1") ?? (tiles[0] as Tile);
            Tile platformTile = FindTile(tiles, "瓦片1_k_7") ?? FindTile(tiles, "瓦片1_k_3") ?? groundTile;

            // Paint ground row
            for (int x = -15; x <= 15; x++)
            {
                groundMap.SetTile(new Vector3Int(x, -3, 0), groundTile);
                groundMap.SetTile(new Vector3Int(x, -4, 0), groundTile);
            }

            // Paint platforms
            for (int x = 5; x <= 9; x++)
                groundMap.SetTile(new Vector3Int(x, 0, 0), platformTile);

            for (int x = -8; x <= -5; x++)
                groundMap.SetTile(new Vector3Int(x, 1, 0), platformTile);

            // Add decorations
            Tile decorTile = FindTile(tiles, "瓦片2_k_0");
            if (decorTile != null)
            {
                decorMap.SetTile(new Vector3Int(-10, -2, 0), decorTile);
                decorMap.SetTile(new Vector3Int(12, -2, 0), FindTile(tiles, "瓦片2_k_2") ?? decorTile);
            }

            Debug.Log("[TilemapSetup2] Painted basic ground layout with " + 62 + " ground tiles");
        }

        // Adjust camera
        var camObj = GameObject.Find("Main Camera");
        if (camObj != null)
        {
            var camCtrl = camObj.GetComponent<CameraController>();
            if (camCtrl != null)
                camCtrl.SetBounds(-15f, 15f, -5f, 10f);
        }
    }

    static Tile FindTile(List<TileBase> tiles, string name)
    {
        foreach (var t in tiles)
        {
            if (t != null && t.name == name)
                return t as Tile;
        }
        return null;
    }
}
