using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 敌人控制器，管理敌人AI行为。
    /// </summary>
    public class EnemyController : CharacterBase
    {
        [Header("Enemy Config")]
        [SerializeField] private EnemyType enemyType = EnemyType.Minion;
        [SerializeField] private float detectRange = 5f;
        [SerializeField] private float attackRange = 1.2f;
        [SerializeField] private float attackCooldown = 1.5f;
        [SerializeField] private float chaseSpeed = 2f;
        [SerializeField] private int expReward = 20;
        [SerializeField] private int goldReward = 10;

        public EnemyType EnemyType => enemyType;
        public float DetectRange => detectRange;
        public float AttackRange => attackRange;
        public float ChaseSpeed => chaseSpeed;
        public int ExpReward => expReward;
        public int GoldReward => goldReward;

        private Transform target;
        private float attackTimer;
        private float hitTimer;
        private float hitStunTime = 0.3f;
        private Vector2 knockbackVelocity;

        public Transform Target => target;
        public bool HasTarget => target != null;
        public float DistanceToTarget => target != null ? Vector2.Distance(transform.position, target.position) : float.MaxValue;
        public bool AttackReady => attackTimer <= 0f;
        public bool InHitStun => hitTimer > 0f;

        protected override void Awake()
        {
            base.Awake();
            // 设置默认属性
            moveSpeed = chaseSpeed;
        }

        protected override void RegisterStates()
        {
            stateMachine.RegisterState(CharacterState.Idle, new EnemyIdleState(this));
            stateMachine.RegisterState(CharacterState.Walk, new EnemyChaseState(this));
            stateMachine.RegisterState(CharacterState.Run, new EnemyChaseState(this));
            stateMachine.RegisterState(CharacterState.Attack1, new EnemyAttackState(this));
            stateMachine.RegisterState(CharacterState.Hit, new EnemyHitState(this));
            stateMachine.RegisterState(CharacterState.Die, new EnemyDieState(this));
        }

        protected override void Update()
        {
            base.Update();

            if (attackTimer > 0f)
                attackTimer -= Time.deltaTime;

            if (hitTimer > 0f)
                hitTimer -= Time.deltaTime;

            // 应用击退速度
            if (knockbackVelocity != Vector2.zero)
            {
                rb.velocity = knockbackVelocity;
                knockbackVelocity = Vector2.MoveTowards(knockbackVelocity, Vector2.zero, 20f * Time.deltaTime);
                if (knockbackVelocity.sqrMagnitude < 0.1f)
                    knockbackVelocity = Vector2.zero;
            }
        }

        /// <summary>
        /// 查找玩家目标。
        /// </summary>
        public void FindTarget()
        {
            if (target != null) return;
            var player = FindObjectOfType<PlayerController>();
            if (player != null && !player.IsDead)
            {
                float dist = Vector2.Distance(transform.position, player.transform.position);
                if (dist <= detectRange)
                    target = player.transform;
            }
        }

        /// <summary>
        /// 丢失目标。
        /// </summary>
        public void LoseTarget()
        {
            if (target == null) return;
            float dist = Vector2.Distance(transform.position, target.position);
            if (dist > detectRange * 1.5f)
                target = null;
        }

        /// <summary>
        /// 向目标移动。
        /// </summary>
        public void MoveTowardsTarget()
        {
            if (target == null) return;

            float dir = Mathf.Sign(target.position.x - transform.position.x);
            FaceDirection(dir);

            Vector2 vel = rb.velocity;
            vel.x = chaseSpeed * dir;
            rb.velocity = vel;
        }

        /// <summary>
        /// 停止移动。
        /// </summary>
        public void StopMove()
        {
            Vector2 vel = rb.velocity;
            vel.x = 0f;
            rb.velocity = vel;
        }

        /// <summary>
        /// 执行攻击。
        /// </summary>
        public void DoAttack()
        {
            attackTimer = attackCooldown;
            ChangeState(CharacterState.Attack1);
        }

        /// <summary>
        /// 受击处理。
        /// </summary>
        public override void TakeDamage(DamageInfo damage)
        {
            base.TakeDamage(damage);

            if (!isDead)
            {
                hitTimer = hitStunTime;

                // 击退
                if (damage.KnockbackForce > 0f && damage.Attacker != null)
                {
                    Vector2 dir = (transform.position - damage.Attacker.Position).normalized;
                    knockbackVelocity = dir * damage.KnockbackForce;
                }

                ChangeState(CharacterState.Hit);
            }
        }

        protected override void Die()
        {
            base.Die();
            // 死亡后延迟销毁
            Destroy(gameObject, 2f);
        }
    }
}
