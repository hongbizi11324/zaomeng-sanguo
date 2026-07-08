namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 伤害信息结构体，传递给TakeDamage方法。
    /// </summary>
    public struct DamageInfo
    {
        /// <summary>伤害数值（最终值）</summary>
        public int Amount;

        /// <summary>是否暴击</summary>
        public bool IsCrit;

        /// <summary>暴击倍率</summary>
        public float CritMultiplier;

        /// <summary>伤害类型</summary>
        public DamageType Type;

        /// <summary>是否被格挡</summary>
        public bool IsBlocked;

        /// <summary>是否被闪避</summary>
        public bool IsDodged;

        /// <summary>攻击者</summary>
        public ICharacter Attacker;

        /// <summary>来源ID（技能ID/普攻段数等）</summary>
        public string SourceId;

        /// <summary>击退力度（0=不击退）</summary>
        public float KnockbackForce;

        /// <summary>硬直时间（秒）</summary>
        public float StunDuration;

        public static DamageInfo Create(int amount, DamageType type = DamageType.Physical)
        {
            return new DamageInfo
            {
                Amount = amount,
                Type = type,
                IsCrit = false,
                CritMultiplier = 1f,
                IsBlocked = false,
                IsDodged = false,
                KnockbackForce = 0f,
                StunDuration = 0f,
            };
        }
    }
}
