using UnityEngine;
using UnityEngine.UI;
using ZaoMengSanGuo.Core;
using ZaoMengSanGuo.Game;

namespace ZaoMengSanGuo.UI.HUD
{
    /// <summary>
    /// 战斗HUD：血条、蓝条、技能栏。
    /// 通过EventBus监听玩家属性变化。
    /// </summary>
    public class BattleHUD : MonoBehaviour
    {
        [Header("血条")]
        [SerializeField] private Image _hpFill;
        [SerializeField] private Text _hpText;

        [Header("蓝条")]
        [SerializeField] private Image _mpFill;
        [SerializeField] private Text _mpText;

        [Header("技能栏")]
        [SerializeField] private Image[] _skillIcons = new Image[4];
        [SerializeField] private Image[] _skillCooldowns = new Image[4];

        [Header("BOSS血条")]
        [SerializeField] private GameObject _bossBar;
        [SerializeField] private Image _bossHpFill;
        [SerializeField] private Text _bossNameText;

        private ICharacter _player;

        private void Start()
        {
            EventBus.Instance.Subscribe<PlayerStatsChangedEvent>(OnStatsChanged);
        }

        private void OnDestroy()
        {
            if (EventBus.HasInstance)
                EventBus.Instance.Unsubscribe<PlayerStatsChangedEvent>(OnStatsChanged);
        }

        public void SetPlayer(ICharacter player)
        {
            _player = player;
            UpdateStats();
        }

        private void OnStatsChanged(PlayerStatsChangedEvent evt)
        {
            UpdateHP(evt.CurrentHp, evt.MaxHp);
            UpdateMP(evt.CurrentMp, evt.MaxMp);
        }

        public void UpdateHP(int current, int max)
        {
            if (_hpFill) _hpFill.fillAmount = max > 0 ? (float)current / max : 0;
            if (_hpText) _hpText.text = $"{current} / {max}";
        }

        public void UpdateMP(int current, int max)
        {
            if (_mpFill) _mpFill.fillAmount = max > 0 ? (float)current / max : 0;
            if (_mpText) _mpText.text = $"{current} / {max}";
        }

        public void ShowBossBar(string bossName)
        {
            if (_bossBar) _bossBar.SetActive(true);
            if (_bossNameText) _bossNameText.text = bossName;
        }

        public void HideBossBar()
        {
            if (_bossBar) _bossBar.SetActive(false);
        }

        public void UpdateBossHP(float percent)
        {
            if (_bossHpFill) _bossHpFill.fillAmount = Mathf.Clamp01(percent);
        }

        private void UpdateStats()
        {
            if (_player == null) return;
            UpdateHP(_player.CurrentHp, _player.MaxHp);
            UpdateMP(_player.CurrentMp, _player.MaxMp);
        }
    }
}
