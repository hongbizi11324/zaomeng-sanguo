using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 玩家控制器，处理输入、移动、跳跃、连招和闪避。
    /// </summary>
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerController : CharacterBase
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float runSpeed = 7f;
        [SerializeField] private float acceleration = 60f;
        [SerializeField] private float deceleration = 60f;
        [SerializeField] private float airControlMultiplier = 0.6f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 14f;
        [SerializeField] private int maxJumpCount = 2;
        [SerializeField] private float coyoteTime = 0.15f;
        [SerializeField] private float jumpBufferTime = 0.15f;

        [Header("Dodge")]
        [SerializeField] private float dodgeForce = 10f;
        [SerializeField] private float dodgeDuration = 0.35f;
        [SerializeField] private float dodgeIFrames = 0.3f;

        [Header("Combat")]
        [SerializeField] private float comboResetTime = 0.8f;
        [SerializeField] private int[] attackDamages = { 8, 10, 15 };
        [SerializeField] private int heavyAttackDamage = 25;
        [SerializeField] private float attackCancelTime = 0.15f;

        // 输入
        private PlayerInput input;

        // 移动
        private float currentSpeed;
        private float coyoteTimer;
        private float jumpBufferTimer;

        // 跳跃
        private int jumpCount;

        // 连招
        private int currentComboStep;
        private float comboTimer;

        // 取消帧
        private bool canCancelAttack;
        private float attackStateTimer;

        // 属性
        public PlayerInput Input => input;
        public float WalkSpeed => walkSpeed;
        public float RunSpeed => runSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float AirControlMultiplier => airControlMultiplier;
        public float JumpForce => jumpForce;
        public int MaxJumpCount => maxJumpCount;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;
        public float DodgeForce => dodgeForce;
        public float DodgeDuration => dodgeDuration;
        public float DodgeIFrames => dodgeIFrames;
        public float ComboResetTime => comboResetTime;
        public float AttackCancelTime => attackCancelTime;

        public int CurrentComboStep => currentComboStep;
        public bool CanCancelAttack => canCancelAttack;
        public bool IsAttacking => currentState == CharacterState.Attack1 ||
                                    currentState == CharacterState.Attack2 ||
                                    currentState == CharacterState.Attack3 ||
                                    currentState == CharacterState.HeavyAttack;
        public bool IsInAir => !IsGrounded();

        protected override void Awake()
        {
            base.Awake();
            input = GetComponent<PlayerInput>();
            jumpCount = maxJumpCount;
        }

        protected override void RegisterStates()
        {
            // 注册所有玩家状态
            stateMachine.RegisterState(CharacterState.Idle, new PlayerIdleState(this));
            stateMachine.RegisterState(CharacterState.Walk, new PlayerWalkState(this));
            stateMachine.RegisterState(CharacterState.Run, new PlayerWalkState(this, true));
            stateMachine.RegisterState(CharacterState.Jump, new PlayerJumpState(this));
            stateMachine.RegisterState(CharacterState.Fall, new PlayerJumpState(this));
            stateMachine.RegisterState(CharacterState.Land, new PlayerJumpState(this));
            stateMachine.RegisterState(CharacterState.Attack1, new PlayerAttackState(this, 1));
            stateMachine.RegisterState(CharacterState.Attack2, new PlayerAttackState(this, 2));
            stateMachine.RegisterState(CharacterState.Attack3, new PlayerAttackState(this, 3));
            stateMachine.RegisterState(CharacterState.HeavyAttack, new PlayerHeavyAttackState(this));
            stateMachine.RegisterState(CharacterState.AirAttack, new PlayerAirAttackState(this));
            stateMachine.RegisterState(CharacterState.Dodge, new PlayerDodgeState(this));
            stateMachine.RegisterState(CharacterState.Hit, new PlayerHitState(this));
            stateMachine.RegisterState(CharacterState.Die, new PlayerDieState(this));
        }

        protected override void Update()
        {
            base.Update();

            // 连招重置计时
            if (currentComboStep > 0 && !IsAttacking)
            {
                comboTimer -= Time.deltaTime;
                if (comboTimer <= 0f)
                    currentComboStep = 0;
            }

            // 郊狼时间
            if (IsGrounded())
            {
                coyoteTimer = coyoteTime;
                jumpCount = maxJumpCount;
            }
            else
            {
                coyoteTimer -= Time.deltaTime;
            }

            // 跳跃缓冲
            if (jumpBufferTimer > 0f)
                jumpBufferTimer -= Time.deltaTime;

            // 取消帧计时
            if (IsAttacking)
            {
                attackStateTimer -= Time.deltaTime;
                canCancelAttack = attackStateTimer <= 0f;
            }
        }

        /// <summary>
        /// 应用水平移动，根据加速度/减速度平滑过渡。
        /// </summary>
        public void Move(float direction, bool isRunning)
        {
            float targetSpeed = (isRunning ? runSpeed : walkSpeed) * direction;

            if (!IsGrounded())
                targetSpeed *= airControlMultiplier;

            float accel = Mathf.Abs(direction) > 0.01f ? acceleration : deceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accel * Time.fixedDeltaTime);

            Vector2 vel = rb.velocity;
            vel.x = currentSpeed;
            rb.velocity = vel;

            if (Mathf.Abs(direction) > 0.01f)
                FaceDirection(direction);
        }

        /// <summary>
        /// 执行跳跃。支持二段跳、郊狼时间、跳跃缓冲。
        /// </summary>
        public bool DoJump()
        {
            if (jumpCount > 0 || coyoteTimer > 0f)
            {
                Vector2 vel = rb.velocity;
                vel.y = jumpForce;
                rb.velocity = vel;

                if (coyoteTimer > 0f && jumpCount == maxJumpCount)
                {
                    // 使用郊狼时间，不消耗跳跃次数
                    coyoteTimer = 0f;
                }
                else
                {
                    jumpCount--;
                }

                jumpBufferTimer = 0f;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 缓存跳跃输入。
        /// </summary>
        public void BufferJump()
        {
            jumpBufferTimer = jumpBufferTime;
        }

        /// <summary>
        /// 尝试执行缓冲的跳跃。
        /// </summary>
        public bool TryBufferedJump()
        {
            if (jumpBufferTimer > 0f && (IsGrounded() || coyoteTimer > 0f))
            {
                jumpBufferTimer = 0f;
                return DoJump();
            }
            return false;
        }

        /// <summary>
        /// 开始攻击连招。
        /// </summary>
        public void StartAttack()
        {
            if (!IsAttacking || canCancelAttack)
            {
                currentComboStep++;
                if (currentComboStep > 3)
                    currentComboStep = 1;

                comboTimer = comboResetTime;
                canCancelAttack = false;
                attackStateTimer = attackCancelTime;

                ChangeState((CharacterState)((int)CharacterState.Attack1 + currentComboStep - 1));
            }
        }

        /// <summary>
        /// 开始重击。
        /// </summary>
        public void StartHeavyAttack()
        {
            if (!IsAttacking || canCancelAttack)
            {
                canCancelAttack = false;
                ChangeState(CharacterState.HeavyAttack);
            }
        }

        /// <summary>
        /// 开始空中攻击。
        /// </summary>
        public void StartAirAttack()
        {
            if (!IsGrounded() && currentState != CharacterState.AirAttack)
            {
                ChangeState(CharacterState.AirAttack);
            }
        }

        /// <summary>
        /// 执行闪避。
        /// </summary>
        public void DoDodge()
        {
            ChangeState(CharacterState.Dodge);
            SetInvincible(dodgeIFrames);
        }

        /// <summary>
        /// 施加闪避位移。
        /// </summary>
        public void ApplyDodgeVelocity()
        {
            Vector2 vel = rb.velocity;
            vel.x = dodgeForce * facingDirection;
            vel.y = 0f;
            rb.velocity = vel;
        }

        /// <summary>
        /// 获取当前攻击伤害值。
        /// </summary>
        public int GetAttackDamage(int comboStep)
        {
            if (comboStep >= 1 && comboStep <= attackDamages.Length)
                return GetEffectiveAttack() + attackDamages[comboStep - 1];
            return GetEffectiveAttack();
        }

        /// <summary>
        /// 获取重击伤害值。
        /// </summary>
        public int GetHeavyAttackDamage()
        {
            return GetEffectiveAttack() + heavyAttackDamage;
        }

        /// <summary>
        /// 重置连招。
        /// </summary>
        public void ResetCombo()
        {
            currentComboStep = 0;
            comboTimer = 0f;
        }

        /// <summary>
        /// 设置取消帧状态。
        /// </summary>
        public void SetCanCancel(bool value)
        {
            canCancelAttack = value;
        }

        // ===== 动画事件回调 =====

        /// <summary>动画事件：攻击判定帧激活</summary>
        public void OnAttackHitboxActivate()
        {
            // 由HitboxController监听处理
        }

        /// <summary>动画事件：攻击判定帧关闭</summary>
        public void OnAttackHitboxDeactivate()
        {
            // 由HitboxController监听处理
        }

        /// <summary>动画事件：动画播放结束</summary>
        public void OnAnimationEnd()
        {
            if (IsAttacking)
            {
                canCancelAttack = false;
                if (IsGrounded())
                    ChangeState(CharacterState.Idle);
                else
                    ChangeState(CharacterState.Fall);
            }
        }

        public override void TakeDamage(DamageInfo damage)
        {
            base.TakeDamage(damage);
            EventBus.Instance.Publish(new PlayerStatsChangedEvent
            {
                MaxHp = maxHp,
                CurrentHp = currentHp,
                MaxMp = maxMp,
                CurrentMp = currentMp,
                Attack = GetEffectiveAttack(),
                Defense = GetEffectiveDefense()
            });
        }
    }
}
