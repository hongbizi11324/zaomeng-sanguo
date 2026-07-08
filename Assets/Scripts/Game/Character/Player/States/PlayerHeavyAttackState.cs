using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerHeavyAttackState : IState<CharacterState>
    {
        private PlayerController player;
        private float windupTimer;
        private float windupDuration = 0.3f;

        public PlayerHeavyAttackState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            player.Animator.SetInteger("State", (int)CharacterState.HeavyAttack);
            player.Animator.SetTrigger("HeavyAttack");

            Vector2 vel = player.RB.velocity;
            vel.x *= 0.1f;
            player.RB.velocity = vel;

            player.SetCanCancel(false);
            windupTimer = windupDuration;
        }

        public void Update(float deltaTime)
        {
            if (player.IsDead) return;

            windupTimer -= deltaTime;

            // 前摇期间可以闪避取消
            if (windupTimer > 0f && player.Input.DodgePressed)
            {
                player.DoDodge();
                return;
            }

            // 前摇结束后进入可取消帧
            if (windupTimer <= 0f)
            {
                player.SetCanCancel(true);
            }
        }

        public void FixedUpdate(float fixedDeltaTime) { }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return targetState == CharacterState.Dodge ||
                   targetState == CharacterState.Hit ||
                   targetState == CharacterState.Die ||
                   targetState == CharacterState.Idle ||
                   targetState == CharacterState.Fall;
        }
    }
}
