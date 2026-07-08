using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using ZaoMengSanGuo.UI.Menu;

namespace ZaoMengSanGuo.EditorTools
{
    public static class RebuildButtonsTool
    {
        [MenuItem("Tools/造梦三国/重建按钮")]
        public static void Rebuild()
        {
            var btnColor  = new Color(0.361f, 0.290f, 0.227f, 1f);
            var textColor = new Color(0.961f, 0.902f, 0.784f, 1f);

            var whiteSprite = Sprite.Create(
                Texture2D.whiteTexture,
                new Rect(0, 0, 1, 1),
                new Vector2(0.5f, 0.5f), 100);

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            var container = GameObject.Find("ButtonContainer");
            if (container == null)
            {
                Debug.LogError("[RebuildButtons] ButtonContainer not found!");
                return;
            }

            for (int i = container.transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(container.transform.GetChild(i).gameObject);
            }

            string[,] btnData = {
                { "StartGameButton",    "\u5f00\u59cb\u6e38\u620f" },
                { "ContinueGameButton", "\u7ee7\u7eed\u6e38\u620f" },
                { "SettingsButton",     "\u8bbe\u7f6e" },
                { "AboutButton",        "\u5173\u4e8e" },
                { "QuitButton",         "\u9000\u51fa\u6e38\u620f" },
            };

            Button startBtn = null, continueBtn = null, settingsBtn = null, aboutBtn = null, quitBtn = null;

            for (int i = 0; i < 5; i++)
            {
                var go = new GameObject(btnData[i, 0]);
                go.transform.SetParent(container.transform, false);
                var rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(320, 60);
                var img = go.AddComponent<Image>();
                img.sprite = whiteSprite;
                img.color = btnColor;
                img.type = Image.Type.Simple;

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
                txt.text = btnData[i, 1];
                txt.font = font;
                txt.fontSize = 28;
                txt.color = textColor;
                txt.alignment = TextAnchor.MiddleCenter;
                txt.raycastTarget = false;

                switch (i)
                {
                    case 0: startBtn = btn; break;
                    case 1: continueBtn = btn; break;
                    case 2: settingsBtn = btn; break;
                    case 3: aboutBtn = btn; break;
                    case 4: quitBtn = btn; break;
                }

                Debug.Log($"[RebuildButtons] Created: {btnData[i, 0]} -> {btnData[i, 1]}");
            }

            var canvas = GameObject.Find("Canvas");
            if (canvas != null)
            {
                var controller = canvas.GetComponent<MainMenuController>();
                if (controller != null)
                {
                    var so = new SerializedObject(controller);
                    so.FindProperty("_startGameButton").objectReferenceValue = startBtn;
                    so.FindProperty("_continueGameButton").objectReferenceValue = continueBtn;
                    so.FindProperty("_settingsButton").objectReferenceValue = settingsBtn;
                    so.FindProperty("_aboutButton").objectReferenceValue = aboutBtn;
                    so.FindProperty("_quitButton").objectReferenceValue = quitBtn;
                    so.ApplyModifiedProperties();
                    Debug.Log("[RebuildButtons] Controller references rebinded.");
                }
            }

            var scene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[RebuildButtons] Done! 5 buttons rebuilt with text + white sprite.");
        }
    }
}
