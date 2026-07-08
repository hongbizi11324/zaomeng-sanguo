using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 敌人待机状态，检测玩家进入警戒范围。
    /// </summary>
    public class EnemyIdleState : IState<CharacterState>
    {
        private EnemyController enemy;

        public EnemyIdleState(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Animator.SetInteger("State", (int)CharacterState.Idle);
            enemy.StopMove();
        }

        public void Update(float deltaTime)
        {
            if (enemy.IsDead) return;

            enemy.FindTarget();
            if (enemy.HasTarget && enemy.DistanceToTarget <= enemy.DetectRange)
            {
                enemy.ChangeState(CharacterState.Walk);
            }
        }

        public void FixedUpdate(float deltaTime) { }
        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Walk ||
                   targetState == CharacterState.Hit ||
                   targetState == CharacterState.Die;
        }
    }

    /// <summary>
    /// 敌人追击状态，向玩家移动。
    /// </summary>
    public class EnemyChaseState : IState<CharacterState>
    {
        private EnemyController enemy;

        public EnemyChaseState(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Animator.SetInteger("State", (int)CharacterState.Walk);
        }

        public void Update(float deltaTime)
        {
            if (enemy.IsDead) return;

            if (!enemy.HasTarget)
            {
                enemy.ChangeState(CharacterState.Idle);
                return;
            }

            enemy.LoseTarget();

            // 进入攻击范围
            if (enemy.DistanceToTarget <= enemy.AttackRange && enemy.AttackReady)
            {
                enemy.DoAttack();
                return;
            }
        }

        public void FixedUpdate(float deltaTime)
        {
            if (enemy.HasTarget && enemy.DistanceToTarget > enemy.AttackRange)
            {
                enemy.MoveTowardsTarget();
            }
            else
            {
                enemy.StopMove();
            }
        }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Idle ||
                   targetState == CharacterState.Attack1 ||
                   targetState == CharacterState.Hit ||
                   targetState == CharacterState.Die;
        }
    }

    /// <summary>
    /// 敌人攻击状态。
    /// </summary>
    public class EnemyAttackState : IState<CharacterState>
    {
        private EnemyController enemy;
        private float timer;
        private float attackDuration = 0.5f;

        public EnemyAttackState(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Animator.SetInteger("State", (int)CharacterState.Attack1);
            enemy.Animator.SetTrigger("Attack");
            enemy.StopMove();
            timer = attackDuration;

            // 朝向玩家
            if (enemy.HasTarget)
            {
                float dir = Mathf.Sign(enemy.Target.position.x - enemy.transform.position.x);
                enemy.FaceDirection(dir);
            }
        }

        public void Update(float deltaTime)
        {
            timer -= deltaTime;
            if (timer <= 0f)
            {
                enemy.ChangeState(CharacterState.Walk);
            }
        }

        public void FixedUpdate(float deltaTime) { }
        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Walk ||
                   targetState == CharacterState.Hit ||
                   targetState == CharacterState.Die;
        }
    }

    /// <summary>
    /// 敌人受击状态。
    /// </summary>
    public class EnemyHitState : IState<CharacterState>
    {
        private EnemyController enemy;

        public EnemyHitState(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Animator.SetInteger("State", (int)CharacterState.Hit);
        }

        public void Update(float deltaTime)
        {
            if (!enemy.InHitStun)
            {
                if (enemy.HasTarget)
                    enemy.ChangeState(CharacterState.Walk);
                else
                    enemy.ChangeState(CharacterState.Idle);
            }
        }

        public void FixedUpdate(float deltaTime) { }
        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Walk ||
                   targetState == CharacterState.Idle ||
                   targetState == CharacterState.Die;
        }
    }

    /// <summary>
    /// 敌人死亡状态。
    /// </summary>
    public class EnemyDieState : IState<CharacterState>
    {
        private EnemyController enemy;

        public EnemyDieState(EnemyController enemy)
        {
            this.enemy = enemy;
        }

        public void Enter()
        {
            enemy.Animator.SetInteger("State", (int)CharacterState.Die);
            enemy.StopMove();
            enemy.RB.isKinematic = true;
        }

        public void Update(float deltaTime) { }
        public void FixedUpdate(float deltaTime) { }
        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return false;
        }
    }
}
