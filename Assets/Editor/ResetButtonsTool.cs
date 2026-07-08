using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ZaoMengSanGuo.EditorTools
{
    public static class ResetButtonsTool
    {
        [MenuItem("Tools/造梦三国/恢复按钮为纯色样式")]
        public static void Reset()
        {
            var btnColor  = new Color(0.361f, 0.290f, 0.227f, 1f);
            var textColor = new Color(0.961f, 0.902f, 0.784f, 1f);

            string[] names = { "StartGameButton", "ContinueGameButton", "SettingsButton", "AboutButton", "QuitButton" };

            foreach (var name in names)
            {
                var go = GameObject.Find(name);
                if (go == null)
                {
                    Debug.LogWarning($"[ResetButtons] 找不到: {name}");
                    continue;
                }

                // 重置按钮 Image：sprite=null（纯色），color=棕色
                var img = go.GetComponent<Image>();
                if (img != null)
                {
                    img.sprite = null;
                    img.color = btnColor;
                }

                // 重置按钮文字颜色
                var txt = go.GetComponentInChildren<Text>();
                if (txt != null)
                    txt.color = textColor;

                Debug.Log($"[ResetButtons] 已重置: {name}");
            }

            var scene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[ResetButtons] 完成！");
        }
    }
}
