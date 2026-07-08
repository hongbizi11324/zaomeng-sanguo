using System.Collections.Generic;
using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    // ==================== 角色相关事件 ====================

    /// <summary>角色受伤事件</summary>
    public class CharacterHurtEvent : GameEvent
    {
        public ICharacter Target;
        public ICharacter Attacker;
        public int Damage;
        public bool IsCrit;
        public DamageType DamageType;
    }

    /// <summary>角色死亡事件</summary>
    public class CharacterDeathEvent : GameEvent
    {
        public ICharacter Character;
        public ICharacter Killer;
    }

    /// <summary>角色回血事件</summary>
    public class CharacterHealEvent : GameEvent
    {
        public ICharacter Target;
        public int HealAmount;
    }

    /// <summary>角色状态变化事件</summary>
    public class CharacterStateChangedEvent : GameEvent
    {
        public ICharacter Character;
        public CharacterState OldState;
        public CharacterState NewState;
    }

    /// <summary>玩家属性变化事件</summary>
    public class PlayerStatsChangedEvent : GameEvent
    {
        public int MaxHp;
        public int CurrentHp;
        public int MaxMp;
        public int CurrentMp;
        public int Attack;
        public int Defense;
    }

    // ==================== 战斗相关事件 ====================

    /// <summary>技能释放事件</summary>
    public class SkillCastEvent : GameEvent
    {
        public ICharacter Caster;
        public string SkillId;
        public string SkillName;
    }

    /// <summary>技能命中事件</summary>
    public class SkillHitEvent : GameEvent
    {
        public ICharacter Caster;
        public ICharacter Target;
        public string SkillId;
        public int Damage;
    }

    /// <summary>攻击命中事件</summary>
    public class AttackHitEvent : GameEvent
    {
        public ICharacter Attacker;
        public ICharacter Target;
        public int Damage;
        public bool IsCrit;
        public bool IsBlocked;
        public bool IsDodged;
    }

    /// <summary>闪避事件</summary>
    public class DodgeEvent : GameEvent
    {
        public ICharacter Dodger;
        public ICharacter Attacker;
    }

    // ==================== 关卡相关事件 ====================

    /// <summary>关卡开始事件</summary>
    public class LevelStartEvent : GameEvent
    {
        public int LevelId;
        public string LevelName;
    }

    /// <summary>关卡结束事件</summary>
    public class LevelEndEvent : GameEvent
    {
        public int LevelId;
        public LevelRank Rank;
        public int ExpReward;
        public int GoldReward;
        public List<ItemInfo> Drops;
    }

    /// <summary>区域进入事件</summary>
    public class AreaEnterEvent : GameEvent
    {
        public int AreaId;
        public string AreaName;
    }

    /// <summary>区域清空事件</summary>
    public class AreaClearedEvent : GameEvent
    {
        public int AreaId;
    }

    /// <summary>BOSS出现事件</summary>
    public class BossAppearEvent : GameEvent
    {
        public string BossId;
        public string BossName;
    }

    /// <summary>BOSS阶段变化事件</summary>
    public class BossPhaseChangedEvent : GameEvent
    {
        public string BossId;
        public int OldPhase;
        public int NewPhase;
    }

    // ==================== 物品装备相关事件 ====================

    /// <summary>获得物品事件</summary>
    public class ItemGainedEvent : GameEvent
    {
        public int ItemId;
        public string ItemName;
        public int Quantity;
        public ItemQuality Quality;
    }

    /// <summary>装备变化事件</summary>
    public class EquipmentChangedEvent : GameEvent
    {
        public EquipSlot Slot;
        public ItemInfo OldEquip;
        public ItemInfo NewEquip;
    }

    /// <summary>强化成功事件</summary>
    public class EnhanceSuccessEvent : GameEvent
    {
        public EquipSlot Slot;
        public int OldLevel;
        public int NewLevel;
    }

    /// <summary>强化失败事件</summary>
    public class EnhanceFailEvent : GameEvent
    {
        public EquipSlot Slot;
        public int CurrentLevel;
    }

    // ==================== 武将传承相关事件 ====================

    /// <summary>获得武魂碎片事件</summary>
    public class SoulFragmentGainedEvent : GameEvent
    {
        public string GeneralId;
        public string GeneralName;
        public int Amount;
    }

    /// <summary>武将解锁事件</summary>
    public class GeneralUnlockedEvent : GameEvent
    {
        public string GeneralId;
        public string GeneralName;
    }

    /// <summary>武将升级事件</summary>
    public class GeneralLevelUpEvent : GameEvent
    {
        public string GeneralId;
        public int OldLevel;
        public int NewLevel;
    }

    /// <summary>主武将切换事件</summary>
    public class MainGeneralChangedEvent : GameEvent
    {
        public string OldGeneralId;
        public string NewGeneralId;
    }

    /// <summary>技能解锁事件</summary>
    public class SkillUnlockedEvent : GameEvent
    {
        public string GeneralId;
        public string SkillId;
        public string SkillName;
    }

    // ==================== UI相关事件 ====================

    /// <summary>打开UI事件</summary>
    public class UIOpenEvent : GameEvent
    {
        public string UIName;
    }

    /// <summary>关闭UI事件</summary>
    public class UICloseEvent : GameEvent
    {
        public string UIName;
    }

    /// <summary>飘字事件</summary>
    public class FloatingTextEvent : GameEvent
    {
        public string Text;
        public FloatingTextType Type;
        public Vector3 Position;
    }
}
