using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 跳跃/下落/落地状态，统一管理空中行为。
    /// </summary>
    public class PlayerJumpState : IState<CharacterState>
    {
        private PlayerController player;

        public PlayerJumpState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // 判断是起跳还是下落
            if (player.RB.velocity.y > 0.1f)
            {
                player.Animator.SetInteger("State", (int)CharacterState.Jump);
            }
            else
            {
                player.Animator.SetInteger("State", (int)CharacterState.Fall);
            }
        }

        public void Update(float deltaTime)
        {
            if (player.IsDead) return;

            // 闪避（空中也可以闪避）
            if (player.Input.DodgePressed && player.IsGrounded())
            {
                player.DoDodge();
                return;
            }

            // 空中攻击
            if (player.Input.AttackPressed && !player.IsGrounded())
            {
                player.StartAirAttack();
                return;
            }

            // 落地检测
            if (player.IsGrounded())
            {
                if (player.RB.velocity.y <= 0.1f)
                {
                    player.ChangeState(CharacterState.Idle);
                    return;
                }
            }

            // 跳跃缓冲
            if (player.Input.JumpPressed)
            {
                player.DoJump();
                return;
            }

            // 更新动画
            if (player.RB.velocity.y < -0.1f)
            {
                player.Animator.SetInteger("State", (int)CharacterState.Fall);
            }
            else if (player.RB.velocity.y > 0.1f)
            {
                player.Animator.SetInteger("State", (int)CharacterState.Jump);
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            // 空中移动
            player.Move(player.Input.MoveX, false);
        }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState != CharacterState.Walk && targetState != CharacterState.Run;
        }
    }
}
