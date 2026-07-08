using System.Collections.Generic;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 物品信息。
    /// </summary>
    public class ItemInfo
    {
        public int ItemId;
        public string ItemName;
        public string Description;
        public ItemType Type;
        public ItemQuality Quality;
        public int MaxStack;
        public string IconPath;
        public int SellPrice;

        // 装备专用
        public EquipSlot EquipSlot;
        public int AttackBonus;
        public int DefenseBonus;
        public int HpBonus;
        public int MpBonus;
        public float CritRateBonus;
        public float CritDamageBonus;
        public float MoveSpeedBonus;
        public float AttackSpeedBonus;

        // 强化
        public int EnhanceLevel;

        // 额外属性（随机词条）
        public List<ExtraStat> ExtraStats = new List<ExtraStat>();

        // 套装
        public string SetId;
        public string SetName;
    }

    /// <summary>额外属性词条</summary>
    public struct ExtraStat
    {
        public string StatName;
        public float Value;
        public bool IsPercentage;
    }
}
