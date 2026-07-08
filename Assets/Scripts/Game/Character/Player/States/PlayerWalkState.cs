using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerWalkState : IState<CharacterState>
    {
        private PlayerController player;
        private bool isRunning;

        public PlayerWalkState(PlayerController player, bool isRunning = false)
        {
            this.player = player;
            this.isRunning = isRunning;
        }

        public void Enter()
        {
            CharacterState state = isRunning ? CharacterState.Run : CharacterState.Walk;
            player.Animator.SetInteger("State", (int)state);
        }

        public void Update(float deltaTime)
        {
            if (player.IsDead) return;

            // 闪避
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

            if (player.Input.HeavyAttackPressed)
            {
                player.StartHeavyAttack();
                return;
            }

            // 切换走/跑
            if (isRunning && !player.Input.RunHeld)
            {
                player.ChangeState(CharacterState.Walk);
                return;
            }
            if (!isRunning && player.Input.RunHeld && Mathf.Abs(player.Input.MoveX) > 0.01f)
            {
                player.ChangeState(CharacterState.Run);
                return;
            }

            // 停止移动 -> Idle
            if (Mathf.Abs(player.Input.MoveX) < 0.01f)
            {
                player.ChangeState(CharacterState.Idle);
                return;
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            player.Move(player.Input.MoveX, isRunning);
        }

        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return true;
        }
    }
}
