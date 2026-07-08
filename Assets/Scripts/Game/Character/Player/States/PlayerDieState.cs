using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    public class PlayerDieState : IState<CharacterState>
    {
        private PlayerController player;

        public PlayerDieState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            player.Animator.SetInteger("State", (int)CharacterState.Die);
            player.RB.velocity = Vector2.zero;
            player.RB.isKinematic = true;
        }

        public void Update(float deltaTime) { }
        public void FixedUpdate(float fixedDeltaTime) { }
        public void Exit() { }

        public bool CanTransitionTo(CharacterState targetState)
        {
            return false;
        }
    }
}
