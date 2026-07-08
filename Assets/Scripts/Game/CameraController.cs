using UnityEngine;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 摄像机控制器，跟随玩家并支持屏幕震动。
    /// </summary>
    public class CameraController : Singleton<CameraController>
    {
        [Header("Follow")]
        [SerializeField] private Transform target;
        [SerializeField] private float smoothTime = 0.1f;
        [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
        [SerializeField] private Vector2 lookahead = new Vector2(2f, 0.5f);

        [Header("Bounds")]
        [SerializeField] private float minX = float.MinValue;
        [SerializeField] private float maxX = float.MaxValue;
        [SerializeField] private float minY = float.MinValue;
        [SerializeField] private float maxY = float.MaxValue;

        [Header("Shake")]
        [SerializeField] private float shakeDecay = 5f;
        [SerializeField] private float shakeFrequency = 30f;

        private Camera cam;
        private Vector3 velocity = Vector3.zero;
        private float shakeAmount = 0f;
        private float shakeTimer = 0f;

        protected override void OnSingletonInit()
        {
            base.OnSingletonInit();
            cam = GetComponent<Camera>();
        }

        void LateUpdate()
        {
            if (target == null)
            {
                // 自动查找玩家
                var player = FindObjectOfType<PlayerController>();
                if (player != null)
                    target = player.transform;
                else return;
            }

            // 计算目标位置（加入前瞻偏移）
            Vector3 targetPos = target.position + offset;

            // 前瞻：根据玩家速度偏移
            Rigidbody2D targetRb = target.GetComponent<Rigidbody2D>();
            if (targetRb != null)
            {
                float velX = Mathf.Clamp(targetRb.velocity.x * 0.3f, -lookahead.x, lookahead.x);
                float velY = Mathf.Clamp(targetRb.velocity.y * 0.2f, -lookahead.y, lookahead.y);
                targetPos.x += velX;
                targetPos.y += velY;
            }

            // 边界限制
            targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
            targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

            // 平滑移动
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref velocity, smoothTime);

            // 屏幕震动
            if (shakeTimer > 0f)
            {
                shakeTimer -= Time.deltaTime;
                shakeAmount = Mathf.MoveTowards(shakeAmount, 0f, shakeDecay * Time.deltaTime);

                Vector2 shakeOffset = Random.insideUnitCircle * shakeAmount;
                transform.position += (Vector3)shakeOffset;
            }
        }

        /// <summary>
        /// 触发屏幕震动。
        /// </summary>
        public void Shake(float amount)
        {
            if (amount > shakeAmount)
            {
                shakeAmount = amount;
                shakeTimer = amount / shakeDecay + 0.1f;
            }
        }

        /// <summary>
        /// 设置摄像机边界。
        /// </summary>
        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            this.minX = minX;
            this.maxX = maxX;
            this.minY = minY;
            this.maxY = maxY;
        }

        /// <summary>
        /// 设置跟随目标。
        /// </summary>
        public void SetTarget(Transform target)
        {
            this.target = target;
        }
    }
}
