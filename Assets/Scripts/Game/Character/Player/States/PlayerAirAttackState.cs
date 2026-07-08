using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerAirAttackState : IState<CharacterState>
    {
        private PlayerController player;
        private bool hasHit;

        public PlayerAirAttackState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            player.Animator.SetInteger("State", (int)CharacterState.AirAttack);
            player.Animator.SetTrigger("AirAttack");
            hasHit = false;

            // 下劈：施加向下的力
            Vector2 vel = player.RB.velocity;
            vel.y = -8f;
            player.RB.velocity = vel;
        }

        public void Update(float deltaTime)
        {
            if (player.IsDead) return;

            // 落地后回到Idle
            if (player.IsGrounded())
            {
                player.ChangeState(CharacterState.Idle);
                return;
            }

            // 闪避取消
            if (player.Input.DodgePressed)
            {
                player.DoDodge();
                return;
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            // 下劈过程中加速下落
            if (player.RB.velocity.y < 0f)
            {
                Vector2 vel = player.RB.velocity;
                vel.y += Physics2D.gravity.y * 0.5f * fixedDeltaTime;
                player.RB.velocity = vel;
            }
        }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Dodge ||
                   targetState == CharacterState.Die ||
                   targetState == CharacterState.Idle ||
                   targetState == CharacterState.Hit;
        }
    }
}
