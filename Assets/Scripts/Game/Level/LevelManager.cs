using UnityEngine;
using UnityEngine.SceneManagement;
using ZaoMengSanGuo.Core;
using ZaoMengSanGuo.Game;

namespace ZaoMengSanGuo.Game.Level
{
    /// <summary>
    /// 关卡管理器：管理关卡流程、区域推进、评价结算。
    /// </summary>
    public class LevelManager : Singleton<LevelManager>
    {
        [Header("关卡配置")]
        [SerializeField] private int _levelId = 1;
        [SerializeField] private string _levelName = "雁门关外";
        [SerializeField] private float _standardClearTime = 300f; // 5分钟标准

        [Header("玩家")]
        [SerializeField] private Transform _playerSpawnPoint;

        [Header("结算")]
        [SerializeField] private GameObject _clearPanel;

        private float _levelTimer = 0f;
        private bool _levelStarted = false;
        private bool _levelEnded = false;

        public float LevelTimer => _levelTimer;
        public int LevelId => _levelId;

        protected override void OnSingletonInit()
        {
            StartLevel();
        }

        private void Update()
        {
            if (_levelStarted && !_levelEnded)
                _levelTimer += Time.deltaTime;
        }

        public void StartLevel()
        {
            _levelTimer = 0f;
            _levelStarted = true;
            _levelEnded = false;

            EventBus.Instance.Publish(new LevelStartEvent
            {
                LevelId = _levelId,
                LevelName = _levelName
            });

            Debug.Log($"[LevelManager] 关卡开始: {_levelName} (ID: {_levelId})");
        }

        /// <summary>所有区域清空，关卡完成</summary>
        public void EndLevel(int playerHp, int playerMaxHp, bool noDeath)
        {
            if (_levelEnded) return;
            _levelEnded = true;

            var rank = CalculateRank(playerHp, playerMaxHp, noDeath);
            EventBus.Instance.Publish(new LevelEndEvent
            {
                LevelId = _levelId,
                Rank = rank,
                ExpReward = 100,
                GoldReward = 50
            });

            Debug.Log($"[LevelManager] 关卡完成! 评价: {rank}, 用时: {_levelTimer:F1}s");

            if (_clearPanel) _clearPanel.SetActive(true);
        }

        private LevelRank CalculateRank(int hp, int maxHp, bool noDeath)
        {
            float hpPercent = maxHp > 0 ? (float)hp / maxHp : 0f;
            bool fastClear = _levelTimer < _standardClearTime * 0.6f;

            if (noDeath && fastClear) return LevelRank.SSS;
            if (noDeath) return LevelRank.SS;
            if (hpPercent > 0.8f) return LevelRank.S;
            if (hpPercent > 0.6f) return LevelRank.A;
            if (hpPercent > 0.4f) return LevelRank.B;
            return LevelRank.C;
        }

        public Transform GetPlayerSpawnPoint()
        {
            return _playerSpawnPoint;
        }

        public void ReturnToMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
