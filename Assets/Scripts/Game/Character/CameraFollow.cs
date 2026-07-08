using UnityEngine;

namespace ZaoMengSanGuo.Game.Character
{
    /// <summary>
    /// 摄像机跟随：平滑跟随目标，带边界限制和震动。
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("目标")]
        [SerializeField] private Transform _target;

        [Header("跟随参数")]
        [SerializeField] private float _smoothSpeed = 5f;
        [SerializeField] private Vector2 _offset = new Vector2(0, 1.5f);

        [Header("边界限制")]
        [SerializeField] private bool _useBounds = true;
        [SerializeField] private float _minX = -10f;
        [SerializeField] private float _maxX = 10f;
        [SerializeField] private float _minY = 0f;
        [SerializeField] private float _maxY = 5f;

        [Header("震动")]
        [SerializeField] private float _shakeDuration = 0.2f;
        [SerializeField] private float _shakeMagnitude = 0.15f;

        private Camera _camera;
        private float _shakeTimer = 0f;
        private Vector3 _shakeOffset = Vector3.zero;

        public Transform Target
        {
            get => _target;
            set => _target = value;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_camera == null) _camera = Camera.main;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            // 目标位置
            Vector3 desiredPos = (Vector2)_target.position + _offset;

            // 边界限制
            if (_useBounds)
            {
                desiredPos.x = Mathf.Clamp(desiredPos.x, _minX, _maxX);
                desiredPos.y = Mathf.Clamp(desiredPos.y, _minY, _maxY);
            }

            // 平滑移动
            Vector3 smoothed = Vector3.Lerp(
                transform.position,
                new Vector3(desiredPos.x, desiredPos.y, transform.position.z),
                _smoothSpeed * Time.deltaTime);

            // 震动
            if (_shakeTimer > 0)
            {
                _shakeTimer -= Time.deltaTime;
                _shakeOffset = Random.insideUnitCircle * _shakeMagnitude;
                smoothed += (Vector3)_shakeOffset;
            }
            else
            {
                _shakeOffset = Vector3.zero;
            }

            transform.position = smoothed;
        }

        /// <summary>触发屏幕震动</summary>
        public void Shake(float duration = -1, float magnitude = -1)
        {
            _shakeTimer = duration > 0 ? duration : _shakeDuration;
            _shakeMagnitude = magnitude > 0 ? magnitude : _shakeMagnitude;
        }

        /// <summary>设置边界</summary>
        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            _minX = minX;
            _maxX = maxX;
            _minY = minY;
            _maxY = maxY;
        }
    }
}
