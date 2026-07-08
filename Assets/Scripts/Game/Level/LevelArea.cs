using UnityEngine;
using UnityEngine.Events;

namespace ZaoMengSanGuo.Game.Level
{
    /// <summary>
    /// 关卡区域：玩家进入后触发敌人刷新，全清后开门。
    /// </summary>
    public class LevelArea : MonoBehaviour
    {
        [Header("区域配置")]
        [SerializeField] private int _areaId = 0;
        [SerializeField] private string _areaName = "Area";
        [SerializeField] private bool _lockExitUntilCleared = true;
        [SerializeField] private GameObject _exitDoor;

        [Header("敌人刷新点")]
        [SerializeField] private Transform[] _enemySpawnPoints;

        [Header("事件")]
        public UnityEvent OnAreaEnter;
        public UnityEvent OnAreaCleared;

        public int AreaId => _areaId;
        public bool IsCleared { get; private set; }
        public int TotalEnemies { get; private set; }
        public int RemainingEnemies => TotalEnemies - _killedCount;

        private int _killedCount = 0;
        private bool _activated = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_activated) return;
            if (!other.CompareTag("Player")) return;

            _activated = true;
            OnAreaEnter?.Invoke();
            TotalEnemies = _enemySpawnPoints.Length;
            Debug.Log($"[LevelArea] 进入区域 {_areaId}: {_areaName}, 敌人数: {TotalEnemies}");

            if (TotalEnemies == 0)
                Cleared();
        }

        /// <summary>敌人死亡时调用</summary>
        public void OnEnemyKilled()
        {
            _killedCount++;
            if (_killedCount >= TotalEnemies && !IsCleared)
                Cleared();
        }

        private void Cleared()
        {
            IsCleared = true;
            if (_exitDoor) _exitDoor.SetActive(false);
            OnAreaCleared?.Invoke();
            Debug.Log($"[LevelArea] 区域 {_areaId} 已清空！");
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            var col = GetComponent<Collider2D>();
            if (col is BoxCollider2D box)
            {
                Gizmos.DrawCube(transform.position + (Vector3)box.offset, box.size);
            }
        }
    }
}
