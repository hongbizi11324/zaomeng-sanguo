using System;

namespace ZaoMengSanGuo.Game
{
    /// <summary>角色状态枚举</summary>
    public enum CharacterState
    {
        Idle,        // 待机
        Walk,        // 行走
        Run,         // 奔跑
        Jump,        // 跳跃上升
        Fall,        // 下落
        Land,        // 落地
        Attack1,     // 普攻第1段
        Attack2,     // 普攻第2段
        Attack3,     // 普攻第3段
        HeavyAttack, // 重击
        AirAttack,   // 空中攻击
        Skill,       // 技能
        Hit,         // 受击
        Stun,        // 眩晕
        KnockBack,   // 击退
        Dodge,       // 闪避
        Block,       // 防御
        Die,         // 死亡
    }

    /// <summary>伤害类型</summary>
    public enum DamageType
    {
        Physical,    // 物理伤害
        Magical,     // 内力/法术伤害
        True,        // 真实伤害
        Fire,        // 火属性
        Ice,         // 冰属性
        Thunder,     // 雷属性
    }

    /// <summary>Buff类型</summary>
    public enum BuffType
    {
        Buff,     // 增益
        Debuff,   // 减益
        Control,  // 控制（眩晕、冰冻等）
        Dot,      // 持续伤害
        Hot,      // 持续治疗
    }

    /// <summary>物品类型</summary>
    public enum ItemType
    {
        Equipment,   // 装备
        Consumable,  // 消耗品
        Material,    // 材料
        Quest,       // 任务物品
        Currency,    // 货币
    }

    /// <summary>物品品质</summary>
    public enum ItemQuality
    {
        White = 0,   // 凡品
        Green = 1,   // 良品
        Blue = 2,    // 上品
        Purple = 3,  // 极品
        Orange = 4,  // 仙品
        Red = 5,     // 神品
    }

    /// <summary>装备部位</summary>
    public enum EquipSlot
    {
        Weapon,    // 武器
        Helmet,    // 头盔
        Armor,     // 铠甲
        Bracer,    // 护腕
        Boots,     // 鞋子
        Necklace,  // 项链
        Ring1,     // 戒指1
        Ring2,     // 戒指2
    }

    /// <summary>关卡评价等级</summary>
    public enum LevelRank
    {
        D,
        C,
        B,
        A,
        S,
        SS,
        SSS,
    }

    /// <summary>飘字类型</summary>
    public enum FloatingTextType
    {
        NormalDamage,  // 普通伤害
        CritDamage,    // 暴击伤害
        Heal,          // 回血
        Dodge,         // 闪避
        BreakArmor,    // 破甲
        Exp,           // 经验
        MP,            // 回蓝
    }

    /// <summary>敌人类型</summary>
    public enum EnemyType
    {
        Minion,   // 杂兵
        Elite,    // 精英
        MiniBoss, // 小BOSS
        Boss,     // 武将BOSS
    }
}
