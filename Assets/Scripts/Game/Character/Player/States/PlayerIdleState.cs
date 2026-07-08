using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerIdleState : IState<CharacterState>
    {
        private PlayerController player;

        public PlayerIdleState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            player.Animator.SetInteger("State", (int)CharacterState.Idle);
            player.RB.velocity = new Vector2(0f, player.RB.velocity.y);
        }

        public void Update(float deltaTime)
        {
            if (player.IsDead) return;

            // 闪避（最高优先级，可取消任何动作）
            if (player.Input.DodgePressed)
            {
                player.DoDodge();
                return;
            }

            // 跳跃
            if (player.Input.JumpPressed)
            {
                player.ChangeState(CharacterState.Jump);
                return;
            }

            // 攻击
            if (player.Input.AttackPressed)
            {
                player.StartAttack();
                return;
            }

            // 重击
            if (player.Input.HeavyAttackPressed)
            {
                player.StartHeavyAttack();
                return;
            }

            // 移动
            if (Mathf.Abs(player.Input.MoveX) > 0.01f)
            {
                player.ChangeState(player.Input.RunHeld ? CharacterState.Run : CharacterState.Walk);
                return;
            }

            // 缓冲跳跃
            player.TryBufferedJump();
        }

        public void FixedUpdate(float fixedDeltaTime) { }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return true;
        }
    }
}
