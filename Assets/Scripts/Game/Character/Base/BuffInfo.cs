namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// Buff信息结构体。
    /// </summary>
    public struct BuffInfo
    {
        public string BuffId;
        public string BuffName;
        public BuffType Type;

        /// <summary>总持续时间（秒），-1表示永久</summary>
        public float Duration;

        /// <summary>剩余时间（秒）</summary>
        public float RemainingTime;

        /// <summary>当前叠加层数</summary>
        public int StackCount;

        /// <summary>最大叠加层数</summary>
        public int MaxStack;

        // 属性加成
        public int AttackBonus;
        public int DefenseBonus;
        public int HpBonus;
        public int MpBonus;
        public float CritRateBonus;
        public float CritDamageBonus;
        public float MoveSpeedBonus;
        public float AttackSpeedBonus;

        /// <summary>是否已过期</summary>
        public bool IsExpired => Duration > 0 && RemainingTime <= 0;

        /// <summary>更新剩余时间</summary>
        public void Update(float deltaTime)
        {
            if (Duration > 0)
                RemainingTime -= deltaTime;
        }
    }
}
