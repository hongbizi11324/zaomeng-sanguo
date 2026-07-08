using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Linq;
using ZaoMengSanGuo.Game;

public class TilemapSetup
{
    [MenuItem("Tools/Setup Tilemap System")]
    public static void Setup()
    {
        // === Step 1: Slice tile sprite sheets (use _k.png = transparent cutout versions) ===
        Debug.Log("[TilemapSetup] Step 1: Slicing tile sheets (using transparent _k versions)...");
        SliceTileSheet("Assets/Art/Sprites/Level1/瓦片1_k.png", 4, 4);
        SliceTileSheet("Assets/Art/Sprites/Level1/瓦片2_k.png", 4, 4);
        SliceTileSheet("Assets/Art/Sprites/Level1/瓦片3_k.png", 4, 4);
        SliceTileSheet("Assets/Art/Sprites/Level1/瓦片4_k.png", 4, 4);
        SliceTileSheet("Assets/Art/Sprites/Level1/瓦片5_k.png", 4, 4);

        // Wait for asset database to refresh after slicing
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        System.Threading.Thread.Sleep(500); // Give Unity time to process imports

        // === Step 2: Create Tiles folder ===
        if (!AssetDatabase.IsValidFolder("Assets/Art/Sprites/Level1/Tiles"))
            AssetDatabase.CreateFolder("Assets/Art/Sprites/Level1", "Tiles");

        // === Step 3: Create Tile assets from sliced sprites ===
        Debug.Log("[TilemapSetup] Step 2: Creating Tile assets...");
        List<TileBase> allTiles = new List<TileBase>();
        string[] tileSheets = {
            "Assets/Art/Sprites/Level1/瓦片1_k.png",
            "Assets/Art/Sprites/Level1/瓦片2_k.png",
            "Assets/Art/Sprites/Level1/瓦片3_k.png",
            "Assets/Art/Sprites/Level1/瓦片4_k.png",
            "Assets/Art/Sprites/Level1/瓦片5_k.png",
        };

        foreach (string sheetPath in tileSheets)
        {
            var tiles = CreateTilesFromSheet(sheetPath);
            allTiles.AddRange(tiles);
        }
        Debug.Log("[TilemapSetup] Created " + allTiles.Count + " tile assets total.");

        // === Step 4: Create Tile Palette ===
        Debug.Log("[TilemapSetup] Step 3: Creating Tile Palette...");
        CreateTilePalette(allTiles);

        // === Step 5: Create Grid + Tilemap in scene ===
        Debug.Log("[TilemapSetup] Step 4: Creating Tilemap in scene...");
        SetupTilemapInScene();

        // === Step 6: Save ===
        var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);

        Debug.Log("[TilemapSetup] ===== COMPLETE =====");
        Debug.Log("[TilemapSetup] Now open: Window > 2D > Tile Palette to start painting!");
    }

    static void SliceTileSheet(string path, int cols, int rows)
    {
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex == null)
        {
            Debug.LogWarning("[TilemapSetup] Could not load: " + path);
            return;
        }

        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.spritePixelsPerUnit = 64;
        importer.maxTextureSize = 4096;
        importer.SaveAndReimport();

        // Auto-slice using Unity's internal API
        Rect[] rects = UnityEditorInternal.InternalSpriteUtility.GenerateAutomaticSpriteRectangles(tex, 0, 8);

        List<SpriteMetaData> metaData = new List<SpriteMetaData>();
        string sheetName = Path.GetFileNameWithoutExtension(path);
        int index = 0;

        foreach (Rect r in rects)
        {
            // Skip very small rects (noise)
            if (r.width < 16 || r.height < 16) continue;

            metaData.Add(new SpriteMetaData
            {
                name = sheetName + "_" + index,
                rect = r,
                pivot = new Vector2(0.5f, 0f),
                alignment = 9,
            });
            index++;
        }

        importer.spritesheet = metaData.ToArray();
        importer.SaveAndReimport();

        Debug.Log("[TilemapSetup] Sliced " + path + " -> " + metaData.Count + " sprites");
    }

    static List<TileBase> CreateTilesFromSheet(string sheetPath)
    {
        List<TileBase> tiles = new List<TileBase>();
        string sheetName = Path.GetFileNameWithoutExtension(sheetPath);

        // Load all sub-sprites
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(sheetPath);
        List<Sprite> sprites = new List<Sprite>();

        foreach (var asset in assets)
        {
            if (asset is Sprite s)
                sprites.Add(s);
        }

        sprites.Sort((a, b) =>
        {
            // Sort by Y (top to bottom) then X (left to right)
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

            // Check if already exists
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

        return tiles;
    }

    static void CreateTilePalette(List<TileBase> tiles)
    {
        // Create a Grid for the palette
        string palettePath = "Assets/Art/Sprites/Level1/Tiles/TilePalette.prefab";

        // Create palette GameObject
        GameObject paletteObj = new GameObject("TilePalette");
        Grid grid = paletteObj.AddComponent<Grid>();

        Tilemap paletteMap = new GameObject("Layer1").AddComponent<Tilemap>();
        paletteMap.transform.SetParent(paletteObj.transform, false);
        paletteMap.gameObject.AddComponent<TilemapRenderer>();

        // Place tiles in a grid layout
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

        // Save as prefab
        bool success;
        PrefabUtility.SaveAsPrefabAsset(paletteObj, palettePath, out success);

        if (success)
            Debug.Log("[TilemapSetup] Tile Palette saved to: " + palettePath);
        else
            Debug.LogWarning("[TilemapSetup] Failed to save Tile Palette prefab");

        Object.DestroyImmediate(paletteObj);
    }

    static void SetupTilemapInScene()
    {
        // Remove old placeholder Ground if it exists
        var oldGround = GameObject.Find("Ground");
        if (oldGround != null)
        {
            Object.DestroyImmediate(oldGround);
            Debug.Log("[TilemapSetup] Removed old placeholder Ground");
        }

        // Also remove Platform1
        var oldPlat = GameObject.Find("Platform1");
        if (oldPlat != null)
        {
            Object.DestroyImmediate(oldPlat);
            Debug.Log("[TilemapSetup] Removed old Platform1");
        }

        // Find LevelRoot
        GameObject levelRoot = GameObject.Find("LevelRoot");
        if (levelRoot == null)
        {
            levelRoot = new GameObject("LevelRoot");
        }

        // Create Grid + Tilemap
        GameObject gridObj = new GameObject("Grid");
        gridObj.transform.SetParent(levelRoot.transform, false);
        Grid grid = gridObj.AddComponent<Grid>();
        grid.cellSize = new Vector3(1f, 1f, 1f);
        grid.cellLayout = GridLayout.CellLayout.Rectangle;
        grid.cellSwizzle = GridLayout.CellSwizzle.XYZ;

        // Ground Tilemap (collision)
        GameObject groundTilemapObj = new GameObject("Ground_Tilemap");
        groundTilemapObj.transform.SetParent(gridObj.transform, false);
        groundTilemapObj.layer = LayerMask.NameToLayer("Ground");

        Tilemap groundMap = groundTilemapObj.AddComponent<Tilemap>();
        TilemapRenderer groundRenderer = groundTilemapObj.AddComponent<TilemapRenderer>();
        groundRenderer.sortingOrder = 1;

        TilemapCollider2D groundCollider = groundTilemapObj.AddComponent<TilemapCollider2D>();
        CompositeCollider2D composite = groundTilemapObj.AddComponent<CompositeCollider2D>();
        groundCollider.usedByComposite = true;

        Rigidbody2D rb = groundTilemapObj.GetComponent<Rigidbody2D>();
        if (rb == null) rb = groundTilemapObj.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        // Decorations Tilemap (no collision)
        GameObject decorTilemapObj = new GameObject("Decor_Tilemap");
        decorTilemapObj.transform.SetParent(gridObj.transform, false);

        Tilemap decorMap = decorTilemapObj.AddComponent<Tilemap>();
        TilemapRenderer decorRenderer = decorTilemapObj.AddComponent<TilemapRenderer>();
        decorRenderer.sortingOrder = 2;

        // Paint a basic ground layout (flat ground at the bottom)
        Debug.Log("[TilemapSetup] Painting basic ground layout...");

        // Load tiles for painting
        Tile groundTile = LoadTileByName("瓦片1_k_0");
        Tile groundTile2 = LoadTileByName("瓦片1_k_1");
        Tile groundTile3 = LoadTileByName("瓦片3_k_0");

        Tile selectedGroundTile = groundTile ?? groundTile2 ?? groundTile3;

        if (selectedGroundTile != null)
        {
            // Paint a horizontal line of ground tiles
            for (int x = -15; x <= 15; x++)
            {
                // Bottom row (solid ground)
                groundMap.SetTile(new Vector3Int(x, -3, 0), selectedGroundTile);
                groundMap.SetTile(new Vector3Int(x, -4, 0), selectedGroundTile);
            }

            // Add a platform
            Tile platformTile = LoadTileByName("瓦片1_k_7") ?? selectedGroundTile;
            for (int x = 5; x <= 9; x++)
            {
                groundMap.SetTile(new Vector3Int(x, 0, 0), platformTile);
            }

            // Another platform
            for (int x = -8; x <= -5; x++)
            {
                groundMap.SetTile(new Vector3Int(x, 1, 0), platformTile);
            }

            Debug.Log("[TilemapSetup] Painted basic ground layout");
        }
        else
        {
            Debug.LogWarning("[TilemapSetup] Could not find ground tiles for auto-painting. Use Tile Palette to paint manually.");
        }

        // Add some decorations
        Tile decorTile = LoadTileByName("瓦片2_k_0");
        if (decorTile != null)
        {
            decorMap.SetTile(new Vector3Int(-10, -2, 0), decorTile);
            decorMap.SetTile(new Vector3Int(3, -2, 0), LoadTileByName("瓦片2_k_1") ?? decorTile);
            decorMap.SetTile(new Vector3Int(12, -2, 0), LoadTileByName("瓦片2_k_2") ?? decorTile);
        }

        // Adjust player position to be above the ground
        var player = GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = new Vector3(0, 0, 0);
        }

        // Adjust camera bounds
        var camObj = GameObject.Find("Main Camera");
        if (camObj != null)
        {
            var camCtrl = camObj.GetComponent<CameraController>();
            if (camCtrl != null)
            {
                camCtrl.SetBounds(-15f, 15f, -5f, 10f);
            }
        }
    }

    static Tile LoadTileByName(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:Tile", new[] { "Assets/Art/Sprites/Level1/Tiles" });
        if (guids.Length == 0) return null;
        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        return AssetDatabase.LoadAssetAtPath<Tile>(path);
    }

    [MenuItem("Tools/Open Tile Palette Window")]
    public static void OpenTilePalette()
    {
        // Open the Tile Palette editor window
        var windowType = System.Type.GetType("UnityEditor.TilePaletteEditorWindow, UnityEditor");
        if (windowType != null)
        {
            var window = EditorWindow.GetWindow(windowType, false, "Tile Palette", true);
            window.Show();
        }
        else
        {
            // Alternative: try menu item
            EditorApplication.ExecuteMenuItem("Window/2D/Tile Palette");
        }
        Debug.Log("[TilemapSetup] Tile Palette window opened. Select the palette from the dropdown.");
    }
}
