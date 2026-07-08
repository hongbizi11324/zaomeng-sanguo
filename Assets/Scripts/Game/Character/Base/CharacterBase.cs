using System;
using System.Collections.Generic;
using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 角色基类，玩家和敌人的共同父类。
    /// 管理属性、状态、战斗交互和组件引用。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Collider2D))]
    public abstract class CharacterBase : MonoBehaviour, ICharacter
    {
        [Header("Base Stats")]
        [SerializeField] protected int maxHp = 100;
        [SerializeField] protected int maxMp = 50;
        [SerializeField] protected int attack = 10;
        [SerializeField] protected int defense = 5;
        [SerializeField] protected float critRate = 0.1f;
        [SerializeField] protected float critDamage = 1.5f;
        [SerializeField] protected float moveSpeed = 5f;
        [SerializeField] protected float attackSpeed = 1f;

        [Header("Combat")]
        [SerializeField] protected float invincibleDuration = 0.5f;
        [SerializeField] protected float hitStunDuration = 0.3f;
        [SerializeField] protected float knockbackResistance = 0f;

        // Components
        protected Rigidbody2D rb;
        protected Animator animator;
        protected SpriteRenderer spriteRenderer;
        protected Collider2D mainCollider;

        // Runtime state
        protected int currentHp;
        protected int currentMp;
        protected bool isDead = false;
        protected bool isInvincible = false;
        protected float invincibleTimer = 0f;
        protected CharacterState currentState = CharacterState.Idle;
        protected float facingDirection = 1f; // 1 = right, -1 = left

        // Buffs
        protected List<BuffInfo> activeBuffs = new List<BuffInfo>();

        // FSM
        protected StateMachine<CharacterState> stateMachine;

        // Events
        public event Action<DamageInfo> OnHurt;
        public event Action<int> OnHeal;
        public event Action OnDeath;
        public event Action<CharacterState> OnStateChanged;

        // Properties
        public int MaxHp => maxHp;
        public int CurrentHp => currentHp;
        public int MaxMp => maxMp;
        public int CurrentMp => currentMp;
        public int Attack => attack;
        public int Defense => defense;
        public float CritRate => critRate;
        public float CritDamage => critDamage;
        public float MoveSpeed => moveSpeed;
        public float AttackSpeed => attackSpeed;
        public bool IsDead => isDead;
        public bool IsInvincible => isInvincible;
        public CharacterState CurrentState => currentState;
        public Vector3 Position => transform.position;
        public Transform Transform => transform;
        public Rigidbody2D RB => rb;
        public Animator Animator => animator;
        public SpriteRenderer SpriteRenderer => spriteRenderer;
        public float FacingDirection => facingDirection;
        public StateMachine<CharacterState> StateMachine => stateMachine;

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            mainCollider = GetComponent<Collider2D>();

            currentHp = maxHp;
            currentMp = maxMp;

            stateMachine = new StateMachine<CharacterState>();
        }

        protected virtual void Start()
        {
            RegisterStates();
            stateMachine.SetInitialState(CharacterState.Idle);
        }

        protected virtual void Update()
        {
            if (isDead) return;

            stateMachine.Update(Time.deltaTime);

            // Update invincibility timer
            if (isInvincible)
            {
                invincibleTimer -= Time.deltaTime;
                if (invincibleTimer <= 0f)
                    isInvincible = false;
            }

            // Update buffs
            UpdateBuffs(Time.deltaTime);
        }

        protected virtual void FixedUpdate()
        {
            if (isDead) return;
            stateMachine.FixedUpdate(Time.fixedDeltaTime);
        }

        protected abstract void RegisterStates();

        public virtual void ChangeState(CharacterState newState)
        {
            if (currentState == newState) return;
            if (stateMachine.ChangeState(newState))
            {
                var oldState = currentState;
                currentState = newState;
                OnStateChanged?.Invoke(newState);

                // Update animator
                animator.SetInteger("State", (int)newState);
            }
        }

        public virtual void TakeDamage(DamageInfo damage)
        {
            if (isDead || isInvincible) return;

            if (damage.IsDodged)
            {
                EventBus.Instance.Publish(new DodgeEvent { Dodger = this, Attacker = damage.Attacker });
                return;
            }

            int finalDamage = damage.Amount;
            currentHp -= finalDamage;

            // Trigger invincibility
            isInvincible = true;
            invincibleTimer = invincibleDuration;

            // Publish events
            OnHurt?.Invoke(damage);
            EventBus.Instance.Publish(new CharacterHurtEvent
            {
                Target = this,
                Attacker = damage.Attacker,
                Damage = finalDamage,
                IsCrit = damage.IsCrit,
                DamageType = damage.Type
            });

            // Floating text
            EventBus.Instance.Publish(new FloatingTextEvent
            {
                Text = finalDamage.ToString(),
                Type = damage.IsCrit ? FloatingTextType.CritDamage : FloatingTextType.NormalDamage,
                Position = transform.position + Vector3.up * 1.5f
            });

            if (currentHp <= 0)
            {
                currentHp = 0;
                Die();
            }
            else
            {
                // Enter hit state if not in a super armor state
                if (currentState != CharacterState.Attack3 &&
                    currentState != CharacterState.HeavyAttack)
                {
                    ChangeState(CharacterState.Hit);
                }
            }
        }

        public virtual void Heal(int amount)
        {
            if (isDead) return;
            currentHp = Mathf.Min(currentHp + amount, maxHp);
            OnHeal?.Invoke(amount);
            EventBus.Instance.Publish(new CharacterHealEvent { Target = this, HealAmount = amount });

            EventBus.Instance.Publish(new FloatingTextEvent
            {
                Text = "+" + amount,
                Type = FloatingTextType.Heal,
                Position = transform.position + Vector3.up * 1.5f
            });
        }

        public virtual void HealMp(int amount)
        {
            currentMp = Mathf.Min(currentMp + amount, maxMp);
        }

        public virtual void AddBuff(BuffInfo buff)
        {
            // Check if buff already exists
            for (int i = 0; i < activeBuffs.Count; i++)
            {
                var existing = activeBuffs[i];
                if (existing.BuffId == buff.BuffId)
                {
                    if (existing.StackCount < existing.MaxStack)
                    {
                        existing.StackCount++;
                        activeBuffs[i] = existing;
                    }
                    return;
                }
            }
            activeBuffs.Add(buff);
        }

        public virtual void RemoveBuff(string buffId)
        {
            activeBuffs.RemoveAll(b => b.BuffId == buffId);
        }

        protected virtual void UpdateBuffs(float deltaTime)
        {
            for (int i = activeBuffs.Count - 1; i >= 0; i--)
            {
                var buff = activeBuffs[i];
                buff.Update(deltaTime);
                activeBuffs[i] = buff;
                if (buff.IsExpired)
                    activeBuffs.RemoveAt(i);
            }
        }

        public virtual void SetInvincible(float duration)
        {
            isInvincible = true;
            invincibleTimer = duration;
        }

        /// <summary>
        /// Flip character to face target direction.
        /// </summary>
        public virtual void FaceDirection(float dir)
        {
            if (dir == 0) return;
            facingDirection = dir > 0 ? 1f : -1f;
            spriteRenderer.flipX = facingDirection < 0;
        }

        protected virtual void Die()
        {
            isDead = true;
            ChangeState(CharacterState.Die);
            rb.velocity = Vector2.zero;
            OnDeath?.Invoke();
            EventBus.Instance.Publish(new CharacterDeathEvent
            {
                Character = this,
                Killer = null
            });
        }

        /// <summary>
        /// Get the effective attack with buff bonuses.
        /// </summary>
        public int GetEffectiveAttack()
        {
            int bonus = 0;
            foreach (var buff in activeBuffs)
                bonus += buff.AttackBonus;
            return attack + bonus;
        }

        /// <summary>
        /// Get the effective defense with buff bonuses.
        /// </summary>
        public int GetEffectiveDefense()
        {
            int bonus = 0;
            foreach (var buff in activeBuffs)
                bonus += buff.DefenseBonus;
            return defense + bonus;
        }

        /// <summary>
        /// Check if the character is grounded.
        /// </summary>
        public virtual bool IsGrounded()
        {
            // Simple ground check using raycast
            Vector2 pos = transform.position;
            Bounds bounds = mainCollider.bounds;
            float rayLength = 0.15f;
            int layerMask = LayerMask.GetMask("Ground");

            // Cast 3 rays: center, left, right
            Vector2 leftRay = new Vector2(bounds.min.x + 0.05f, bounds.min.y);
            Vector2 centerRay = new Vector2(pos.x, bounds.min.y);
            Vector2 rightRay = new Vector2(bounds.max.x - 0.05f, bounds.min.y);

            RaycastHit2D hit1 = Physics2D.Raycast(leftRay, Vector2.down, rayLength, layerMask);
            RaycastHit2D hit2 = Physics2D.Raycast(centerRay, Vector2.down, rayLength, layerMask);
            RaycastHit2D hit3 = Physics2D.Raycast(rightRay, Vector2.down, rayLength, layerMask);

            return hit1 || hit2 || hit3;
        }

        protected virtual void OnDestroy()
        {
            OnHurt = null;
            OnHeal = null;
            OnDeath = null;
            OnStateChanged = null;
        }
    }
}
