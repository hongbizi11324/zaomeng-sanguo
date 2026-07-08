using UnityEngine;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 输入处理组件，每帧读取键盘输入。
    /// 边沿触发标志在LateUpdate中重置。
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        // 移动
        public float MoveX { get; private set; }
        public bool RunHeld { get; private set; }

        // 边沿触发
        public bool JumpPressed { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool HeavyAttackPressed { get; private set; }
        public bool DodgePressed { get; private set; }
        public bool Skill1Pressed { get; private set; }
        public bool Skill2Pressed { get; private set; }
        public bool Skill3Pressed { get; private set; }
        public bool Skill4Pressed { get; private set; }
        public bool InteractPressed { get; private set; }

        void Update()
        {
            MoveX = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                MoveX -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                MoveX += 1f;

            RunHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                JumpPressed = true;

            if (Input.GetKeyDown(KeyCode.J))
                AttackPressed = true;

            if (Input.GetKeyDown(KeyCode.K))
                HeavyAttackPressed = true;

            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
                DodgePressed = true;

            if (Input.GetKeyDown(KeyCode.U))
                Skill1Pressed = true;
            if (Input.GetKeyDown(KeyCode.I))
                Skill2Pressed = true;
            if (Input.GetKeyDown(KeyCode.O))
                Skill3Pressed = true;
            if (Input.GetKeyDown(KeyCode.L))
                Skill4Pressed = true;

            if (Input.GetKeyDown(KeyCode.E))
                InteractPressed = true;
        }

        void LateUpdate()
        {
            JumpPressed = false;
            AttackPressed = false;
            HeavyAttackPressed = false;
            DodgePressed = false;
            Skill1Pressed = false;
            Skill2Pressed = false;
            Skill3Pressed = false;
            Skill4Pressed = false;
            InteractPressed = false;
        }
    }
}
