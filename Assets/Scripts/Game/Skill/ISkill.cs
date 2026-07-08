using System;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 技能接口，定义技能的释放、冷却和等级管理。
    /// </summary>
    public interface ISkill
    {
        string SkillId { get; }
        string SkillName { get; }
        int Level { get; }

        /// <summary>冷却时间（秒）</summary>
        float Cooldown { get; }

        /// <summary>当前剩余冷却（秒）</summary>
        float CurrentCooldown { get; }

        /// <summary>MP消耗</summary>
        int MpCost { get; }

        /// <summary>是否可以释放（冷却完毕且MP足够）</summary>
        bool IsReady { get; }

        /// <summary>释放技能</summary>
        /// <param name="caster">释放者</param>
        /// <param name="target">目标（可选）</param>
        /// <returns>是否成功释放</returns>
        bool Cast(ICharacter caster, ICharacter target = null);

        /// <summary>更新冷却（每帧调用）</summary>
        void UpdateCooldown(float deltaTime);

        /// <summary>重置冷却</summary>
        void ResetCooldown();
    }
}
