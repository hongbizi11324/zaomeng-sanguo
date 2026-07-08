using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using ZaoMengSanGuo.Core;
using ZaoMengSanGuo.Game;

namespace ZaoMengSanGuo.UI.Menu
{
    /// <summary>
    /// 主菜单控制器，处理按钮点击和面板切换。
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("按钮")]
        [SerializeField] private Button _startGameButton;
        [SerializeField] private Button _continueGameButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _aboutButton;
        [SerializeField] private Button _quitButton;

        [Header("面板")]
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private GameObject _aboutPanel;

        [Header("场景配置")]
        [SerializeField] private string _battleSceneName = "Battle";

        private void Start()
        {
            BindButtons();
            CloseAllPanels();
        }

        private void BindButtons()
        {
            _startGameButton?.onClick.AddListener(OnStartGame);
            _continueGameButton?.onClick.AddListener(OnContinueGame);
            _settingsButton?.onClick.AddListener(OnSettings);
            _aboutButton?.onClick.AddListener(OnAbout);
            _quitButton?.onClick.AddListener(OnQuit);
        }

        private void CloseAllPanels()
        {
            if (_settingsPanel) _settingsPanel.SetActive(false);
            if (_aboutPanel) _aboutPanel.SetActive(false);
        }

        // ==================== 按钮回调 ====================

        public void OnStartGame()
        {
            EventBus.Instance.Publish(new UIOpenEvent { UIName = "BattleScene" });
            SceneManager.LoadScene(_battleSceneName);
        }

        public void OnContinueGame()
        {
            // TODO: 读取存档
            Debug.Log("[MainMenu] 继续游戏 - TODO: 读取存档");
        }

        public void OnSettings()
        {
            if (_settingsPanel) _settingsPanel.SetActive(true);
        }

        public void OnAbout()
        {
            if (_aboutPanel) _aboutPanel.SetActive(true);
        }

        public void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>关闭面板（给关闭按钮调用）</summary>
        public void ClosePanel(GameObject panel)
        {
            if (panel) panel.SetActive(false);
        }
    }
}
