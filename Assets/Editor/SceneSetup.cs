using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine.UI;
using System.Reflection;
using ZaoMengSanGuo.Game;
using ZaoMengSanGuo.Core;

public class SceneSetup
{
    [MenuItem("Tools/Setup Battle Scene")]
    public static void SetupScene()
    {
        // Create layers if they don't exist
        EnsureLayer("Ground");
        EnsureLayer("Player");
        EnsureLayer("Enemy");
        EnsureLayer("Hitbox");
        EnsureLayer("Hurtbox");

        // Get or create Animator Controller
        AnimatorController animController = CreatePlayerAnimatorController();

        // === Create Level Root ===
        GameObject levelRoot = new GameObject("LevelRoot");

        // === Background ===
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(levelRoot.transform, false);
        ParallaxBackground parallax = bgObj.AddComponent<ParallaxBackground>();

        // Create background layers from the level 1 sprites
        Sprite farSprite = LoadSprite("Assets/Art/Sprites/Level1/", "远景图");
        Sprite midSprite = LoadSprite("Assets/Art/Sprites/Level1/", "中景图");
        Sprite nearSprite = LoadSprite("Assets/Art/Sprites/Level1/", "近景图");

        if (farSprite != null) CreateBackgroundLayer(bgObj.transform, "FarLayer", farSprite, -3, 0.2f);
        if (midSprite != null) CreateBackgroundLayer(bgObj.transform, "MidLayer", midSprite, -2, 0.5f);
        if (nearSprite != null) CreateBackgroundLayer(bgObj.transform, "NearLayer", nearSprite, -1, 0.8f);

        // === Ground ===
        GameObject groundObj = new GameObject("Ground");
        groundObj.transform.SetParent(levelRoot.transform, false);
        groundObj.layer = LayerMask.NameToLayer("Ground");
        groundObj.transform.position = new Vector3(0, -2f, 0);

        SpriteRenderer groundSR = groundObj.AddComponent<SpriteRenderer>();

        // Use a simple colored rectangle for ground
        groundSR.color = new Color(0.3f, 0.25f, 0.2f, 1f);
        groundSR.sortingOrder = 0;
        groundSR.drawMode = SpriteDrawMode.Sliced;
        groundSR.size = new Vector2(60f, 2f);

        // Create a simple sprite for ground
        groundSR.sprite = CreateColorSprite();

        BoxCollider2D groundCollider = groundObj.AddComponent<BoxCollider2D>();
        groundCollider.size = new Vector2(60f, 2f);
        groundCollider.offset = Vector2.zero;

        // Add a platform
        GameObject platform = new GameObject("Platform1");
        platform.transform.SetParent(levelRoot.transform, false);
        platform.layer = LayerMask.NameToLayer("Ground");
        platform.transform.position = new Vector3(8f, 1.5f, 0);
        SpriteRenderer platSR = platform.AddComponent<SpriteRenderer>();
        platSR.sprite = CreateColorSprite();
        platSR.color = new Color(0.35f, 0.3f, 0.25f, 1f);
        platSR.sortingOrder = 0;
        platSR.drawMode = SpriteDrawMode.Sliced;
        platSR.size = new Vector2(6f, 0.5f);
        BoxCollider2D platCol = platform.AddComponent<BoxCollider2D>();
        platCol.size = new Vector2(6f, 0.5f);

        // === Player ===
        GameObject playerObj = new GameObject("Player");
        playerObj.transform.SetParent(levelRoot.transform, false);
        playerObj.transform.position = new Vector3(0, 0, 0);
        playerObj.layer = LayerMask.NameToLayer("Player");

        SpriteRenderer playerSR = playerObj.AddComponent<SpriteRenderer>();
        Sprite playerSprite = LoadFirstSprite("Assets/Art/Sprites/Player/action_zhujue_1.png");
        if (playerSprite != null)
            playerSR.sprite = playerSprite;
        playerSR.sortingOrder = 10;
        playerSR.flipX = false;

        Animator playerAnim = playerObj.AddComponent<Animator>();
        playerAnim.runtimeAnimatorController = animController;

        Rigidbody2D playerRb = playerObj.AddComponent<Rigidbody2D>();
        playerRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        playerRb.freezeRotation = true;
        playerRb.gravityScale = 2.5f;

        BoxCollider2D playerCol = playerObj.AddComponent<BoxCollider2D>();
        playerCol.size = new Vector2(0.8f, 1.5f);
        playerCol.offset = new Vector2(0f, 0.75f);

        playerObj.AddComponent<PlayerInput>();
        PlayerController playerCtrl = playerObj.AddComponent<PlayerController>();
        // Set initial stats
        SetPrivateField(playerCtrl, "maxHp", 200);
        SetPrivateField(playerCtrl, "maxMp", 100);
        SetPrivateField(playerCtrl, "attack", 15);
        SetPrivateField(playerCtrl, "defense", 8);
        SetPrivateField(playerCtrl, "moveSpeed", 5f);

        // Hurtbox (child)
        GameObject hurtbox = new GameObject("Hurtbox");
        hurtbox.transform.SetParent(playerObj.transform, false);
        hurtbox.layer = LayerMask.NameToLayer("Hurtbox");
        hurtbox.transform.localPosition = new Vector3(0, 0.75f, 0);
        BoxCollider2D hurtboxCol = hurtbox.AddComponent<BoxCollider2D>();
        hurtboxCol.isTrigger = true;
        hurtboxCol.size = new Vector2(0.8f, 1.5f);
        HurtboxController hurtCtrl = hurtbox.AddComponent<HurtboxController>();
        hurtCtrl.SetOwner(playerCtrl);

        // Hitbox (child, initially disabled)
        GameObject hitbox = new GameObject("Hitbox");
        hitbox.transform.SetParent(playerObj.transform, false);
        hitbox.layer = LayerMask.NameToLayer("Hitbox");
        hitbox.transform.localPosition = new Vector3(0.8f, 0.75f, 0);
        BoxCollider2D hitboxCol = hitbox.AddComponent<BoxCollider2D>();
        hitboxCol.isTrigger = true;
        hitboxCol.size = new Vector2(1.2f, 1.5f);
        hitboxCol.enabled = false;
        HitboxController hitCtrl = hitbox.AddComponent<HitboxController>();
        hitCtrl.Initialize(playerCtrl, 10, DamageType.Physical, 5f, 1f, "attack");

        // === Enemy ===
        for (int i = 0; i < 3; i++)
        {
            CreateEnemy(levelRoot.transform, new Vector3(5f + i * 2.5f, 0, 0));
        }

        // === Camera ===
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
        }
        mainCam.transform.position = new Vector3(0, 1f, -10f);
        mainCam.orthographic = true;
        mainCam.orthographicSize = 5f;
        mainCam.backgroundColor = new Color(0.15f, 0.12f, 0.1f, 1f);

        CameraController camCtrl = mainCam.GetComponent<CameraController>();
        if (camCtrl == null)
            camCtrl = mainCam.gameObject.AddComponent<CameraController>();
        camCtrl.SetTarget(playerObj.transform);

        // === Managers ===
        GameObject managers = new GameObject("Managers");
        managers.transform.SetParent(levelRoot.transform, false);

        // BattleManager
        GameObject battleMgr = new GameObject("BattleManager");
        battleMgr.transform.SetParent(managers.transform, false);
        battleMgr.AddComponent<BattleManager>();

        // ObjectPoolManager (auto-created by Singleton)
        GameObject poolMgr = new GameObject("ObjectPoolManager");
        poolMgr.transform.SetParent(managers.transform, false);
        poolMgr.AddComponent<ObjectPoolManager>();

        // === Canvas + HUD ===
        GameObject canvasObj = new GameObject("Canvas");
        canvasObj.transform.SetParent(levelRoot.transform, false);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // FloatingTextManager
        GameObject ftmObj = new GameObject("FloatingTextManager");
        ftmObj.transform.SetParent(managers.transform, false);
        FloatingTextManager ftm = ftmObj.AddComponent<FloatingTextManager>();
        SetPrivateField(ftm, "parentCanvas", canvas);

        // === Save Scene ===
        var scene = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);

        Debug.Log("[SceneSetup] Scene setup complete!");
    }

    static void CreateEnemy(Transform parent, Vector3 pos)
    {
        GameObject enemyObj = new GameObject("Enemy_" + pos.x);
        enemyObj.transform.SetParent(parent, false);
        enemyObj.transform.position = pos;
        enemyObj.layer = LayerMask.NameToLayer("Enemy");

        SpriteRenderer enemySR = enemyObj.AddComponent<SpriteRenderer>();
        enemySR.color = new Color(0.8f, 0.3f, 0.3f, 1f);
        enemySR.sortingOrder = 8;
        enemySR.sprite = CreateColorSprite();
        enemySR.drawMode = SpriteDrawMode.Sliced;
        enemySR.size = new Vector2(1f, 1.5f);

        Animator enemyAnim = enemyObj.AddComponent<Animator>();
        // Use a simple animator with State parameter

        Rigidbody2D enemyRb = enemyObj.AddComponent<Rigidbody2D>();
        enemyRb.freezeRotation = true;
        enemyRb.gravityScale = 2.5f;

        BoxCollider2D enemyCol = enemyObj.AddComponent<BoxCollider2D>();
        enemyCol.size = new Vector2(0.8f, 1.5f);
        enemyCol.offset = new Vector2(0f, 0.75f);

        EnemyController enemyCtrl = enemyObj.AddComponent<EnemyController>();
        SetPrivateField(enemyCtrl, "maxHp", 50);
        SetPrivateField(enemyCtrl, "attack", 8);
        SetPrivateField(enemyCtrl, "defense", 2);
        SetPrivateField(enemyCtrl, "moveSpeed", 2f);

        // Hurtbox
        GameObject hurtbox = new GameObject("Hurtbox");
        hurtbox.transform.SetParent(enemyObj.transform, false);
        hurtbox.layer = LayerMask.NameToLayer("Hurtbox");
        hurtbox.transform.localPosition = new Vector3(0, 0.75f, 0);
        BoxCollider2D hCol = hurtbox.AddComponent<BoxCollider2D>();
        hCol.isTrigger = true;
        hCol.size = new Vector2(0.8f, 1.5f);
        HurtboxController hCtrl = hurtbox.AddComponent<HurtboxController>();
        hCtrl.SetOwner(enemyCtrl);

        // Hitbox
        GameObject hitbox = new GameObject("Hitbox");
        hitbox.transform.SetParent(enemyObj.transform, false);
        hitbox.layer = LayerMask.NameToLayer("Hitbox");
        hitbox.transform.localPosition = new Vector3(0.6f, 0.75f, 0);
        BoxCollider2D hitCol = hitbox.AddComponent<BoxCollider2D>();
        hitCol.isTrigger = true;
        hitCol.size = new Vector2(1f, 1.5f);
        hitCol.enabled = false;
        HitboxController hitCtrl = hitbox.AddComponent<HitboxController>();
        hitCtrl.Initialize(enemyCtrl, 8, DamageType.Physical, 3f, 1f, "enemy_attack");
    }

    static AnimatorController CreatePlayerAnimatorController()
    {
        string path = "Assets/Art/Animations/Player/PlayerAnimator.controller";
        // Check if exists
        AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (existing != null) return existing;

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(path);

        // Add parameters
        controller.AddParameter("State", AnimatorControllerParameterType.Int);
        controller.AddParameter("AttackStep", AnimatorControllerParameterType.Int);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("HeavyAttack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("AirAttack", AnimatorControllerParameterType.Trigger);

        // Create a default state
        var rootStateMachine = controller.layers[0].stateMachine;
        var defaultState = rootStateMachine.AddState("Default");
        defaultState.name = "Idle";

        return controller;
    }

    static void CreateBackgroundLayer(Transform parent, string name, Sprite sprite, int sortingOrder, float parallaxSpeed)
    {
        GameObject layer = new GameObject(name);
        layer.transform.SetParent(parent, false);
        SpriteRenderer sr = layer.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = new Vector2(40f, sprite.bounds.size.y * (40f / sprite.bounds.size.x));
    }

    static Sprite LoadSprite(string folder, string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:texture2D", new[] { folder });
        if (guids.Length == 0) return null;
        string path = AssetDatabase.GUIDToAssetPath(guids[0]);
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Sprite LoadFirstSprite(string texturePath)
    {
        // Load all sub-sprites from a multi-sprite texture
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
        foreach (var asset in assets)
        {
            if (asset is Sprite s)
                return s;
        }
        return null;
    }

    static Sprite CreateColorSprite()
    {
        // Create a simple white sprite for placeholder
        Texture2D tex = new Texture2D(4, 4);
        for (int x = 0; x < 4; x++)
            for (int y = 0; y < 4; y++)
                tex.SetPixel(x, y, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }

    static void EnsureLayer(string layerName)
    {
        // Tags and layers are managed via TagManager
        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layersProp = tagManager.FindProperty("layers");
        for (int i = 0; i < layersProp.arraySize; i++)
        {
            if (layersProp.GetArrayElementAtIndex(i).stringValue == layerName)
                return; // Already exists
        }
        // Find empty slot (after built-in layers, starting at index 8)
        for (int i = 8; i < layersProp.arraySize; i++)
        {
            if (string.IsNullOrEmpty(layersProp.GetArrayElementAtIndex(i).stringValue))
            {
                layersProp.GetArrayElementAtIndex(i).stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return;
            }
        }
    }

    static void SetPrivateField(object obj, string fieldName, object value)
    {
        var field = obj.GetType().GetField(fieldName,
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(obj, value);
        }
    }
}
