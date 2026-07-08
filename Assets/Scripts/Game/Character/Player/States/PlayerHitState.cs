using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerHitState : IState<CharacterState>
    {
        private PlayerController player;
        private float timer;
        private float stunDuration = 0.3f;

        public PlayerHitState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            player.Animator.SetInteger("State", (int)CharacterState.Hit);
            timer = stunDuration;
        }

        public void Update(float deltaTime)
        {
            timer -= deltaTime;

            // 闪避可以取消受击硬直
            if (player.Input.DodgePressed)
            {
                player.DoDodge();
                return;
            }

            if (timer <= 0f)
            {
                player.ChangeState(CharacterState.Idle);
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            // 受击硬直中减速
            Vector2 vel = player.RB.velocity;
            vel.x = Mathf.MoveTowards(vel.x, 0f, 40f * fixedDeltaTime);
            player.RB.velocity = vel;
        }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Dodge ||
                   targetState == CharacterState.Die ||
                   targetState == CharacterState.Idle;
        }
    }
}
