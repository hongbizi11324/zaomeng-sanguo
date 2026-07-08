using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using ZaoMengSanGuo.Game.Character;
using ZaoMengSanGuo.Game;
using ZaoMengSanGuo.Game.Level;
using ZaoMengSanGuo.UI.HUD;

namespace ZaoMengSanGuo.EditorTools
{
    /// <summary>
    /// 搭建第一关战斗场景。
    /// 菜单：Tools/造梦三国/搭建战斗场景
    /// </summary>
    public static class BattleSceneSetupTool
    {
        [MenuItem("Tools/造梦三国/搭建战斗场景")]
        public static void Setup()
        {
            var whiteSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f), 100);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            var groundColor = new Color(0.55f, 0.42f, 0.27f, 1f);     // 土黄
            var platformColor = new Color(0.4f, 0.35f, 0.25f, 1f);   // 深土
            var hpBgColor = new Color(0.15f, 0.1f, 0.08f, 0.8f);
            var hpFillColor = new Color(0.8f, 0.15f, 0.1f, 1f);      // 红
            var mpFillColor = new Color(0.1f, 0.3f, 0.8f, 1f);       // 蓝
            var textColor = new Color(0.96f, 0.90f, 0.78f, 1f);      // 米白
            var spawnColor = new Color(0, 1, 0, 0.3f);               // 绿
            var areaColor = new Color(0, 0.5f, 1, 0.15f);             // 蓝
            var doorColor = new Color(0.5f, 0.3f, 0.1f, 1f);          // 棕门

            // ==================== 1. Camera ====================
            var camGO = new GameObject("MainCamera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();
            var camFollow = camGO.AddComponent<CameraFollow>();
            camFollow.SetBounds(-50f, 50f, 0f, 10f);

            // ==================== 2. Ground ====================
            var groundGO = new GameObject("Ground");
            var groundRT = groundGO.AddComponent<RectTransform>();
            groundGO.transform.position = new Vector3(0, -3, 0);
            groundGO.transform.localScale = new Vector3(100, 1, 1);
            var groundSR = groundGO.AddComponent<SpriteRenderer>();
            groundSR.sprite = whiteSprite;
            groundSR.color = groundColor;
            var groundCol = groundGO.AddComponent<BoxCollider2D>();
            groundCol.size = new Vector2(1, 1);
            groundGO.layer = 8; // Ground layer

            // ==================== 3. Player ====================
            var playerGO = new GameObject("Player");
            playerGO.transform.position = new Vector3(-8, 0, 0);
            var playerSR = playerGO.AddComponent<SpriteRenderer>();
            playerSR.sprite = whiteSprite;
            playerSR.color = new Color(0.8f, 0.7f, 0.5f, 1f);
            playerSR.sortingOrder = 10;
            playerGO.transform.localScale = new Vector3(0.8f, 1.5f, 1f);
            var playerRB = playerGO.AddComponent<Rigidbody2D>();
            playerRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            playerRB.freezeRotation = true;
            var playerCol = playerGO.AddComponent<BoxCollider2D>();
            playerCol.size = new Vector2(0.8f, 1.5f);
            playerGO.AddComponent<PlayerInput>();
            var player = playerGO.AddComponent<PlayerController>();

            // 设置摄像机跟随目标
            var camSO = new SerializedObject(camFollow);
            camSO.FindProperty("_target").objectReferenceValue = playerGO.transform;
            camSO.ApplyModifiedProperties();

            // ==================== 4. EnemySpawnPoints ====================
            var spawnsGO = new GameObject("EnemySpawnPoints");

            // Area 1: x=0, 小兵x3
            for (int i = 0; i < 3; i++)
            {
                var sp = CreateSpawnPoint($"Spawn_A1_{i}", new Vector3(2 + i * 1.5f, 0, 0), spawnColor, whiteSprite);
                sp.transform.SetParent(spawnsGO.transform, false);
            }

            // Area 2: x=10, 小兵x4 + 弓兵x2
            for (int i = 0; i < 6; i++)
            {
                var sp = CreateSpawnPoint($"Spawn_A2_{i}", new Vector3(12 + i * 1.5f, 0, 0), spawnColor, whiteSprite);
                sp.transform.SetParent(spawnsGO.transform, false);
            }

            // Area 3: x=22, 小兵x3 + 什长x1
            for (int i = 0; i < 4; i++)
            {
                var sp = CreateSpawnPoint($"Spawn_A3_{i}", new Vector3(24 + i * 1.5f, 0, 0), spawnColor, whiteSprite);
                sp.transform.SetParent(spawnsGO.transform, false);
            }

            // Area 4: x=32, 小兵x5 + 什长x2
            for (int i = 0; i < 7; i++)
            {
                var sp = CreateSpawnPoint($"Spawn_A4_{i}", new Vector3(34 + i * 1.5f, 0, 0), spawnColor, whiteSprite);
                sp.transform.SetParent(spawnsGO.transform, false);
            }

            // BOSS: x=45
            var bossSpawn = CreateSpawnPoint("Spawn_Boss", new Vector3(45, 0, 0), new Color(1, 0, 0, 0.3f), whiteSprite);
            bossSpawn.transform.SetParent(spawnsGO.transform, false);

            // ==================== 5. AreaTriggers ====================
            var areasGO = new GameObject("Areas");

            CreateArea("Area1", new Vector3(0, 0, 0), new Vector2(6, 6), areasGO.transform, whiteSprite, areaColor);
            CreateArea("Area2", new Vector3(12, 0, 0), new Vector2(6, 6), areasGO.transform, whiteSprite, areaColor);
            CreateArea("Area3", new Vector3(24, 0, 0), new Vector2(6, 6), areasGO.transform, whiteSprite, areaColor);
            CreateArea("Area4", new Vector3(36, 0, 0), new Vector2(6, 6), areasGO.transform, whiteSprite, areaColor);
            CreateArea("BossArea", new Vector3(45, 0, 0), new Vector2(8, 6), areasGO.transform, whiteSprite, areaColor);

            // ==================== 6. LevelManager ====================
            var lmGO = new GameObject("LevelManager");
            var lm = lmGO.AddComponent<LevelManager>();
            var lmSO = new SerializedObject(lm);
            lmSO.FindProperty("_playerSpawnPoint").objectReferenceValue = playerGO.transform;
            lmSO.ApplyModifiedProperties();

            // ==================== 7. Canvas (HUD) ====================
            var canvasGO = new GameObject("Canvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGO.AddComponent<GraphicRaycaster>();

            var esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
            esGO.AddComponent<StandaloneInputModule>();

            // --- HP Bar (左上) ---
            var hpBarGO = CreateBar("HPBar", new Vector2(-940, 510), new Vector2(300, 30), hpBgColor, hpFillColor, whiteSprite, canvasGO.transform);
            var hpText = CreateText("HPText", new Vector2(-940, 510), "100 / 100", 16, textColor, font, canvasGO.transform);

            // --- MP Bar (HP下方) ---
            var mpBarGO = CreateBar("MPBar", new Vector2(-940, 470), new Vector2(300, 20), hpBgColor, mpFillColor, whiteSprite, canvasGO.transform);
            var mpText = CreateText("MPText", new Vector2(-940, 470), "50 / 50", 14, textColor, font, canvasGO.transform);

            // --- 技能栏 (底部中间) ---
            for (int i = 0; i < 4; i++)
            {
                var skillGO = new GameObject($"SkillSlot_{i}");
                skillGO.transform.SetParent(canvasGO.transform, false);
                var skillRT = skillGO.AddComponent<RectTransform>();
                skillRT.sizeDelta = new Vector2(64, 64);
                skillRT.anchoredPosition = new Vector2(-96 + i * 70, -480);
                var skillImg = skillGO.AddComponent<Image>();
                skillImg.sprite = whiteSprite;
                skillImg.color = new Color(0.2f, 0.15f, 0.1f, 0.8f);
            }

            // --- BOSS血条 (顶部中间，默认隐藏) ---
            var bossBarGO = new GameObject("BossBar");
            bossBarGO.transform.SetParent(canvasGO.transform, false);
            var bossBarRT = bossBarGO.AddComponent<RectTransform>();
            bossBarRT.sizeDelta = new Vector2(600, 24);
            bossBarRT.anchoredPosition = new Vector2(0, 510);
            var bossBarBg = bossBarGO.AddComponent<Image>();
            bossBarBg.sprite = whiteSprite;
            bossBarBg.color = hpBgColor;

            var bossFillGO = new GameObject("BossFill");
            bossFillGO.transform.SetParent(bossBarGO.transform, false);
            var bossFillRT = bossFillGO.AddComponent<RectTransform>();
            StretchRT(bossFillRT);
            var bossFillImg = bossFillGO.AddComponent<Image>();
            bossFillImg.sprite = whiteSprite;
            bossFillImg.color = new Color(0.6f, 0.1f, 0.1f, 1f);
            bossFillImg.type = Image.Type.Filled;
            bossFillImg.fillMethod = Image.FillMethod.Horizontal;

            var bossNameGO = CreateText("BossName", new Vector2(0, 540), "", 18, textColor, font, canvasGO.transform);

            // --- BattleHUD 组件 ---
            var hud = canvasGO.AddComponent<BattleHUD>();
            var hudSO = new SerializedObject(hud);
            hudSO.FindProperty("_hpFill").objectReferenceValue = hpBarGO.transform.Find("Fill").GetComponent<Image>();
            hudSO.FindProperty("_hpText").objectReferenceValue = hpText;
            hudSO.FindProperty("_mpFill").objectReferenceValue = mpBarGO.transform.Find("Fill").GetComponent<Image>();
            hudSO.FindProperty("_mpText").objectReferenceValue = mpText;
            hudSO.FindProperty("_bossBar").objectReferenceValue = bossBarGO;
            hudSO.FindProperty("_bossHpFill").objectReferenceValue = bossFillImg;
            hudSO.FindProperty("_bossNameText").objectReferenceValue = bossNameGO;
            hudSO.ApplyModifiedProperties();
            bossBarGO.SetActive(false);

            // ==================== 8. 背景占位 ====================
            var bgGO = new GameObject("Background");
            bgGO.transform.position = new Vector3(20, 2, 5);
            bgGO.transform.localScale = new Vector3(100, 15, 1);
            var bgSR = bgGO.AddComponent<SpriteRenderer>();
            bgSR.sprite = whiteSprite;
            bgSR.color = new Color(0.16f, 0.12f, 0.09f, 1f);
            bgSR.sortingOrder = -10;

            // ==================== 9. 关卡结算面板 ====================
            var clearPanel = new GameObject("ClearPanel");
            clearPanel.transform.SetParent(canvasGO.transform, false);
            var cpImg = clearPanel.AddComponent<Image>();
            cpImg.sprite = whiteSprite;
            cpImg.color = new Color(0, 0, 0, 0.7f);
            StretchRT(clearPanel.GetComponent<RectTransform>());
            clearPanel.SetActive(false);

            var clearText = CreateText("ClearText", new Vector2(0, 50), "关卡完成!", 48, textColor, font, clearPanel.transform);

            // 绑定到 LevelManager
            var lmSO2 = new SerializedObject(lm);
            lmSO2.FindProperty("_clearPanel").objectReferenceValue = clearPanel;
            lmSO2.ApplyModifiedProperties();

            // ==================== 保存 ====================
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

            Debug.Log("[BattleSceneSetup] 第一关场景搭建完成!");
            Debug.Log("  - Camera + CameraFollow");
            Debug.Log("  - Ground (Ground layer)");
            Debug.Log("  - Player (Rigidbody2D + Collider2D + PlayerController)");
            Debug.Log("  - 25 EnemySpawnPoints (5 areas)");
            Debug.Log("  - 5 LevelArea triggers");
            Debug.Log("  - Canvas + HP/MP bars + Skill slots + Boss bar");
            Debug.Log("  - LevelManager + ClearPanel");
        }

        static void StretchRT(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static GameObject CreateSpawnPoint(string name, Vector3 pos, Color color, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = 5;
            return go;
        }

        static void CreateArea(string name, Vector3 pos, Vector2 size, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = size;
            col.isTrigger = true;
            var area = go.AddComponent<LevelArea>();
            var so = new SerializedObject(area);
            so.FindProperty("_areaName").stringValue = name;
            so.ApplyModifiedProperties();
        }

        static GameObject CreateBar(string name, Vector2 pos, Vector2 size, Color bgColor, Color fillColor, Sprite sprite, Transform parent)
        {
            var barGO = new GameObject(name);
            barGO.transform.SetParent(parent, false);
            var barRT = barGO.AddComponent<RectTransform>();
            barRT.sizeDelta = size;
            barRT.anchoredPosition = pos;
            var barImg = barGO.AddComponent<Image>();
            barImg.sprite = sprite;
            barImg.color = bgColor;

            var fillGO = new GameObject("Fill");
            fillGO.transform.SetParent(barGO.transform, false);
            var fillRT = fillGO.AddComponent<RectTransform>();
            StretchRT(fillRT);
            var fillImg = fillGO.AddComponent<Image>();
            fillImg.sprite = sprite;
            fillImg.color = fillColor;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillAmount = 1f;

            return barGO;
        }

        static Text CreateText(string name, Vector2 pos, string content, int size, Color color, Font font, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300, 30);
            rt.anchoredPosition = pos;
            var txt = go.AddComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = size;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;
            return txt;
        }
    }
}
