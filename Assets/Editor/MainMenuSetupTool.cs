using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using ZaoMengSanGuo.UI.Menu;

namespace ZaoMengSanGuo.EditorTools
{
    /// <summary>
    /// 一次性工具：搭建主菜单UI层级结构。
    /// 菜单路径：Tools/造梦三国/搭建主菜单UI
    /// </summary>
    public static class MainMenuSetupTool
    {
        [MenuItem("Tools/造梦三国/搭建主菜单UI")]
        public static void Setup()
        {
            // === 颜色（来自美术规范） ===
            var bgColor   = new Color(0.165f, 0.122f, 0.086f, 1f); // 深棕 #2A1F16
            var btnColor  = new Color(0.361f, 0.290f, 0.227f, 1f); // 浅棕 #5C4A3A
            var textColor = new Color(0.961f, 0.902f, 0.784f, 1f); // 米白 #F5E6C8
            var panelBg   = new Color(0.1f, 0.07f, 0.05f, 0.95f); // 半透明黑

            // === 辅助资源 ===
            var whiteSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f), 100);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            // === 辅助方法 ===
            void Stretch(RectTransform rt)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }

            Button MakeBtn(string name, string label, Transform parent)
            {
                var go = new GameObject(name);
                go.transform.SetParent(parent, false);
                var rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(320, 60);
                var img = go.AddComponent<Image>();
                img.sprite = whiteSprite;
                img.color = btnColor;
                var btn = go.AddComponent<Button>();
                var c = btn.colors;
                c.normalColor = Color.white;
                c.highlightedColor = new Color(1.25f, 1.2f, 1.15f, 1f);
                c.pressedColor = new Color(0.7f, 0.65f, 0.6f, 1f);
                c.fadeDuration = 0.1f;
                btn.colors = c;

                var txtGO = new GameObject("Text");
                txtGO.transform.SetParent(go.transform, false);
                var txtRT = txtGO.AddComponent<RectTransform>();
                txtRT.anchorMin = Vector2.zero;
                txtRT.anchorMax = Vector2.one;
                txtRT.offsetMin = Vector2.zero;
                txtRT.offsetMax = Vector2.zero;
                var txt = txtGO.AddComponent<Text>();
                txt.text = label;
                txt.font = font;
                txt.fontSize = 28;
                txt.color = textColor;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.raycastTarget = false;
                return btn;
            }

            GameObject MakePanel(string title, Transform parent)
            {
                // 全屏半透明背景
                var panelGO = new GameObject(title + "Panel");
                panelGO.transform.SetParent(parent, false);
                var bgImg = panelGO.AddComponent<Image>();
                bgImg.sprite = whiteSprite;
                bgImg.color = panelBg;
                Stretch(panelGO.GetComponent<RectTransform>());

                // 居中内容面板
                var contentGO = new GameObject("Panel");
                contentGO.transform.SetParent(panelGO.transform, false);
                var contentRT = contentGO.AddComponent<RectTransform>();
                contentRT.sizeDelta = new Vector2(600, 400);
                var contentImg = contentGO.AddComponent<Image>();
                contentImg.sprite = whiteSprite;
                contentImg.color = btnColor;

                // 标题
                var titleGO = new GameObject("Title");
                titleGO.transform.SetParent(contentGO.transform, false);
                var titleRT = titleGO.AddComponent<RectTransform>();
                titleRT.anchoredPosition = new Vector2(0, 150);
                titleRT.sizeDelta = new Vector2(600, 60);
                var titleText = titleGO.AddComponent<Text>();
                titleText.text = title;
                titleText.font = font;
                titleText.fontSize = 36;
                titleText.color = textColor;
                titleText.alignment = TextAnchor.MiddleCenter;

                // 关闭按钮
                var closeBtn = MakeBtn("CloseButton", "关闭", contentGO.transform);
                var closeRT = closeBtn.GetComponent<RectTransform>();
                closeRT.anchoredPosition = new Vector2(0, -150);
                closeRT.sizeDelta = new Vector2(200, 50);

                panelGO.SetActive(false);
                return panelGO;
            }

            // ==================== 开始搭建 ====================

            // 1. Camera
            var camGO = new GameObject("MainCamera");
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            camGO.tag = "MainCamera";
            camGO.AddComponent<AudioListener>();

            // 2. Canvas
            var canvasGO = new GameObject("Canvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGO.AddComponent<GraphicRaycaster>();

            // 3. EventSystem
            var esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
            esGO.AddComponent<StandaloneInputModule>();

            // 4. 背景（用户拖背景图到 Image.sprite）
            var bgGO = new GameObject("Background");
            bgGO.transform.SetParent(canvasGO.transform, false);
            var bgImg = bgGO.AddComponent<Image>();
            bgImg.sprite = whiteSprite;
            bgImg.color = bgColor;
            Stretch(bgGO.GetComponent<RectTransform>());

            // 5. Logo占位（用户拖Logo图到 Image.sprite）
            var logoGO = new GameObject("Logo");
            logoGO.transform.SetParent(canvasGO.transform, false);
            var logoImg = logoGO.AddComponent<Image>();
            logoImg.sprite = whiteSprite;
            logoImg.color = new Color(1, 1, 1, 0.05f);
            var logoRT = logoGO.GetComponent<RectTransform>();
            logoRT.sizeDelta = new Vector2(600, 200);
            logoRT.anchoredPosition = new Vector2(0, 250);

            // 6. 按钮容器
            var containerGO = new GameObject("ButtonContainer");
            containerGO.transform.SetParent(canvasGO.transform, false);
            var vlg = containerGO.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 20f;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;
            var containerRT = containerGO.GetComponent<RectTransform>();
            containerRT.sizeDelta = new Vector2(320, 380);
            containerRT.anchoredPosition = new Vector2(0, -50);

            // 7. 五个按钮
            var startBtn    = MakeBtn("StartGameButton",    "开始游戏", containerGO.transform);
            var continueBtn = MakeBtn("ContinueGameButton", "继续游戏", containerGO.transform);
            var settingsBtn = MakeBtn("SettingsButton",     "设置",     containerGO.transform);
            var aboutBtn    = MakeBtn("AboutButton",        "关于",     containerGO.transform);
            var quitBtn     = MakeBtn("QuitButton",         "退出游戏", containerGO.transform);

            // 8. 版本号
            var verGO = new GameObject("VersionText");
            verGO.transform.SetParent(canvasGO.transform, false);
            var verRT = verGO.AddComponent<RectTransform>();
            verRT.anchorMin = new Vector2(0, 0);
            verRT.anchorMax = new Vector2(0, 0);
            verRT.pivot = new Vector2(0, 0);
            verRT.anchoredPosition = new Vector2(20, 10);
            verRT.sizeDelta = new Vector2(400, 30);
            var verText = verGO.AddComponent<Text>();
            verText.text = "造梦三国  v0.1.0 Alpha";
            verText.font = font;
            verText.fontSize = 18;
            verText.color = new Color(0.961f, 0.902f, 0.784f, 0.5f);
            verText.alignment = TextAnchor.LowerLeft;

            // 9. 设置面板 + 关于面板
            var settingsPanelGO = MakePanel("Settings", canvasGO.transform);
            var aboutPanelGO = MakePanel("About", canvasGO.transform);

            // 关于面板内容文字
            var apContent = aboutPanelGO.transform.Find("Panel");
            var contentGO = new GameObject("Content");
            contentGO.transform.SetParent(apContent, false);
            var contentRT = contentGO.AddComponent<RectTransform>();
            contentRT.anchoredPosition = new Vector2(0, 20);
            contentRT.sizeDelta = new Vector2(560, 200);
            var contentText = contentGO.AddComponent<Text>();
            contentText.text = "造梦三国\n\n集百家武将之所长，成一己武道之巅峰\n\nv0.1.0 Alpha";
            contentText.font = font;
            contentText.fontSize = 22;
            contentText.color = textColor;
            contentText.alignment = TextAnchor.MiddleCenter;

            // 10. 添加 MainMenuController 并绑定引用
            var controller = canvasGO.AddComponent<MainMenuController>();
            var so = new SerializedObject(controller);
            so.FindProperty("_startGameButton").objectReferenceValue = startBtn;
            so.FindProperty("_continueGameButton").objectReferenceValue = continueBtn;
            so.FindProperty("_settingsButton").objectReferenceValue = settingsBtn;
            so.FindProperty("_aboutButton").objectReferenceValue = aboutBtn;
            so.FindProperty("_quitButton").objectReferenceValue = quitBtn;
            so.FindProperty("_settingsPanel").objectReferenceValue = settingsPanelGO;
            so.FindProperty("_aboutPanel").objectReferenceValue = aboutPanelGO;
            so.ApplyModifiedProperties();

            // 11. 绑定关闭按钮
            var spClose = settingsPanelGO.transform.Find("Panel/CloseButton").GetComponent<Button>();
            var apClose = aboutPanelGO.transform.Find("Panel/CloseButton").GetComponent<Button>();
            spClose.onClick.AddListener(() => controller.ClosePanel(settingsPanelGO));
            apClose.onClick.AddListener(() => controller.ClosePanel(aboutPanelGO));

            // 12. 添加到 Build Settings
            var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            buildScenes.Add(new EditorBuildSettingsScene("Assets/Scenes/MainMenu.scene", true));
            buildScenes.Add(new EditorBuildSettingsScene("Assets/Scenes/Battle.scene", true));
            EditorBuildSettings.scenes = buildScenes.ToArray();

            // 13. 保存场景
            var scene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("[MainMenuSetup] 主菜单搭建完成！Canvas + 5按钮 + 设置/关于面板 + Controller已绑定");
        }
    }
}
