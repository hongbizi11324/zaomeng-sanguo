using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 战斗管理器，负责伤害计算和应用。
    /// </summary>
    public class BattleManager : Singleton<BattleManager>
    {
        [Header("Hit Stop")]
        [SerializeField] private float lightHitStop = 0.02f;
        [SerializeField] private float heavyHitStop = 0.06f;
        [SerializeField] private float critHitStop = 0.1f;

        [Header("Screen Shake")]
        [SerializeField] private float lightShake = 0.1f;
        [SerializeField] private float heavyShake = 0.3f;
        [SerializeField] private float critShake = 0.5f;

        private float hitStopTimer = 0f;

        protected override void OnSingletonInit()
        {
            base.OnSingletonInit();
        }

        private void Update()
        {
            if (hitStopTimer > 0f)
            {
                hitStopTimer -= Time.unscaledDeltaTime;
                if (hitStopTimer <= 0f)
                    Time.timeScale = 1f;
            }
        }

        /// <summary>
        /// 计算最终伤害。
        /// </summary>
        public DamageInfo CalculateDamage(ICharacter attacker, ICharacter defender, int baseDamage,
            DamageType type = DamageType.Physical, float skillMultiplier = 1f, float knockbackForce = 0f)
        {
            int atk = attacker.GetEffectiveAttack();
            int def = defender.GetEffectiveDefense();

            // 基础伤害 = (攻击力 + 技能基础伤害) * 技能倍率
            float rawDamage = (atk + baseDamage) * skillMultiplier;

            // 防御减伤 = 防御力 / (防御力 + 100)
            float damageReduction = def / (float)(def + 100);
            float mitigated = rawDamage * (1f - damageReduction);

            // 暴击判定
            bool isCrit = Random.value < attacker.CritRate;
            float critMult = isCrit ? attacker.CritDamage : 1f;
            float finalDamage = mitigated * critMult;

            // 随机浮动 0.9~1.1
            finalDamage *= Random.Range(0.9f, 1.1f);

            // 闪避判定
            bool isDodged = Random.value < 0.05f; // 基础闪避率5%

            return new DamageInfo
            {
                Amount = Mathf.RoundToInt(finalDamage),
                IsCrit = isCrit,
                CritMultiplier = critMult,
                Type = type,
                IsBlocked = false,
                IsDodged = isDodged,
                Attacker = attacker,
                SourceId = "attack",
                KnockbackForce = knockbackForce,
                StunDuration = isCrit ? 0.3f : 0.1f,
            };
        }

        /// <summary>
        /// 应用伤害到目标。
        /// </summary>
        public void DealDamage(ICharacter attacker, ICharacter target, DamageInfo damage)
        {
            if (target == null || target.IsDead) return;

            // 闪避
            if (damage.IsDodged)
            {
                EventBus.Instance.Publish(new DodgeEvent { Dodger = target, Attacker = attacker });
                EventBus.Instance.Publish(new FloatingTextEvent
                {
                    Text = "MISS",
                    Type = FloatingTextType.Dodge,
                    Position = target.Position + Vector3.up * 1.5f
                });
                return;
            }

            // 应用伤害
            target.TakeDamage(damage);

            // 受击反馈
            ApplyHitFeedback(damage, target);

            // 发布攻击命中事件
            EventBus.Instance.Publish(new AttackHitEvent
            {
                Attacker = attacker,
                Target = target,
                Damage = damage.Amount,
                IsCrit = damage.IsCrit,
                IsBlocked = damage.IsBlocked,
                IsDodged = false
            });
        }

        /// <summary>
        /// 应用受击反馈（屏幕震动、时间停顿等）。
        /// </summary>
        private void ApplyHitFeedback(DamageInfo damage, ICharacter target)
        {
            float stopDuration = 0f;
            float shakeAmount = 0f;

            if (damage.IsCrit)
            {
                stopDuration = critHitStop;
                shakeAmount = critShake;
            }
            else if (damage.Amount > 20)
            {
                stopDuration = heavyHitStop;
                shakeAmount = heavyShake;
            }
            else
            {
                stopDuration = lightHitStop;
                shakeAmount = lightShake;
            }

            // 时间停顿
            if (stopDuration > 0f)
            {
                hitStopTimer = stopDuration;
                Time.timeScale = 0f;
            }

            // 屏幕震动
            if (CameraController.HasInstance)
            {
                CameraController.Instance.Shake(shakeAmount);
            }
        }
    }
}
