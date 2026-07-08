using System.Collections.Generic;
using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 攻击判定框，攻击时激活。
    /// 挂在角色武器或攻击部位上。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HitboxController : MonoBehaviour
    {
        [SerializeField] private int damage = 10;
        [SerializeField] private DamageType damageType = DamageType.Physical;
        [SerializeField] private float knockbackForce = 5f;
        [SerializeField] private float skillMultiplier = 1f;
        [SerializeField] private string sourceId = "attack";

        private Collider2D hitboxCollider;
        private ICharacter owner;
        private HashSet<ICharacter> hitTargets = new HashSet<ICharacter>();

        public int Damage { get => damage; set => damage = value; }
        public float SkillMultiplier { get => skillMultiplier; set => skillMultiplier = value; }
        public string SourceId { get => sourceId; set => sourceId = value; }

        void Awake()
        {
            hitboxCollider = GetComponent<Collider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;
        }

        /// <summary>
        /// 初始化Hitbox。
        /// </summary>
        public void Initialize(ICharacter character, int dmg, DamageType type = DamageType.Physical,
            float knockback = 5f, float multiplier = 1f, string srcId = "attack")
        {
            owner = character;
            damage = dmg;
            damageType = type;
            knockbackForce = knockback;
            skillMultiplier = multiplier;
            sourceId = srcId;
        }

        /// <summary>
        /// 激活攻击判定。
        /// </summary>
        public void Activate()
        {
            hitTargets.Clear();
            hitboxCollider.enabled = true;
        }

        /// <summary>
        /// 关闭攻击判定。
        /// </summary>
        public void Deactivate()
        {
            hitboxCollider.enabled = false;
            hitTargets.Clear();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // 只检测Hurtbox
            HurtboxController hurtbox = other.GetComponent<HurtboxController>();
            if (hurtbox == null) return;

            ICharacter target = hurtbox.Owner;
            if (target == null || target == owner) return;
            if (hitTargets.Contains(target)) return; // 同一攻击不重复判定

            hitTargets.Add(target);

            // 计算伤害
            DamageInfo damageInfo = BattleManager.Instance.CalculateDamage(
                owner, target, damage, damageType, skillMultiplier, knockbackForce);
            damageInfo.SourceId = sourceId;

            // 应用伤害
            BattleManager.Instance.DealDamage(owner, target, damageInfo);

            // 击退
            if (knockbackForce > 0f && !damageInfo.IsDodged)
            {
                Vector2 knockDir = (target.Position - owner.Position).normalized;
                Rigidbody2D targetRb = target.Transform.GetComponent<Rigidbody2D>();
                if (targetRb != null)
                {
                    targetRb.AddForce(knockDir * knockbackForce, ForceMode2D.Impulse);
                }
            }
        }
    }
}
