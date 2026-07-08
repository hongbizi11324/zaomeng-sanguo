using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 普攻连招状态，处理Attack1/2/3。
    /// </summary>
    public class PlayerAttackState : IState<CharacterState>
    {
        private PlayerController player;
        private int comboStep;

        public PlayerAttackState(PlayerController player, int comboStep)
        {
            this.player = player;
            this.comboStep = comboStep;
        }

        public void Enter()
        {
            CharacterState state = (CharacterState)((int)CharacterState.Attack1 + comboStep - 1);
            player.Animator.SetInteger("State", (int)state);
            player.Animator.SetTrigger("Attack");
            player.Animator.SetInteger("AttackStep", comboStep);

            // 停止移动
            Vector2 vel = player.RB.velocity;
            vel.x *= 0.3f;
            player.RB.velocity = vel;

            player.SetCanCancel(false);
        }

        public void Update(float deltaTime)
        {
            if (player.IsDead) return;

            // 闪避可以取消攻击
            if (player.Input.DodgePressed)
            {
                player.DoDodge();
                return;
            }

            // 在取消帧内输入下一段攻击
            if (player.CanCancelAttack && player.Input.AttackPressed)
            {
                player.StartAttack();
                return;
            }

            // 在取消帧内输入重击
            if (player.CanCancelAttack && player.Input.HeavyAttackPressed)
            {
                player.StartHeavyAttack();
                return;
            }
        }

        public void FixedUpdate(float fixedDeltaTime) { }

        public void Exit()
        {
            player.Animator.SetInteger("AttackStep", 0);
        }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Dodge ||
                   targetState == CharacterState.Hit ||
                   targetState == CharacterState.Die ||
                   targetState == CharacterState.Attack1 ||
                   targetState == CharacterState.Attack2 ||
                   targetState == CharacterState.Attack3 ||
                   targetState == CharacterState.HeavyAttack ||
                   targetState == CharacterState.Idle ||
                   targetState == CharacterState.Fall;
        }
    }
}
