using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerDodgeState : IState<CharacterState>
    {
        private PlayerController player;
        private float timer;

        public PlayerDodgeState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            player.Animator.SetInteger("State", (int)CharacterState.Dodge);
            player.SetInvincible(player.DodgeIFrames);
            player.ApplyDodgeVelocity();
            timer = player.DodgeDuration;
        }

        public void Update(float deltaTime)
        {
            timer -= deltaTime;
            if (timer <= 0f)
            {
                if (player.IsGrounded())
                    player.ChangeState(CharacterState.Idle);
                else
                    player.ChangeState(CharacterState.Fall);
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            // 闪避过程中减速
            Vector2 vel = player.RB.velocity;
            vel.x = Mathf.MoveTowards(vel.x, 0f, 30f * fixedDeltaTime);
            player.RB.velocity = vel;
        }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            // 闪避不可被取消
            return targetState == CharacterState.Die;
        }
    }
}
