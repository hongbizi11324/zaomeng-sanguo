using System;
using UnityEngine;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 角色接口（玩家、敌人都实现此接口）。
    /// 统一属性访问、状态管理和战斗交互。
    /// </summary>
    public interface ICharacter
    {
        // 基础属性
        int MaxHp { get; }
        int CurrentHp { get; }
        int MaxMp { get; }
        int CurrentMp { get; }
        int Attack { get; }
        int Defense { get; }
        float CritRate { get; }
        float CritDamage { get; }
        float MoveSpeed { get; }
        float AttackSpeed { get; }

        // 状态
        bool IsDead { get; }
        bool IsInvincible { get; }
        CharacterState CurrentState { get; }

        // 战斗方法
        void TakeDamage(DamageInfo damage);
        void Heal(int amount);
        void HealMp(int amount);
        void AddBuff(BuffInfo buff);
        void RemoveBuff(string buffId);
        void ChangeState(CharacterState newState);

        // 有效属性（含Buff加成）
        int GetEffectiveAttack();
        int GetEffectiveDefense();

        // 位置
        Vector3 Position { get; }
        Transform Transform { get; }

        // 事件
        event Action<DamageInfo> OnHurt;
        event Action<int> OnHeal;
        event Action OnDeath;
        event Action<CharacterState> OnStateChanged;
    }
}
