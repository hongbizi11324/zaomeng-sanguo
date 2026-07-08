using UnityEngine;
using UnityEngine.UI;
using ZaoMengSanGuo.Core;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 飘字管理器，使用对象池管理伤害数字。
    /// </summary>
    public class FloatingTextManager : Singleton<FloatingTextManager>
    {
        [Header("Settings")]
        [SerializeField] private GameObject floatingTextPrefab;
        [SerializeField] private Canvas parentCanvas;
        [SerializeField] private int poolSize = 30;
        [SerializeField] private float lifetime = 0.8f;
        [SerializeField] private float upSpeed = 3f;
        [SerializeField] private float gravity = -5f;

        [Header("Colors")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color critColor = new Color(1f, 0.3f, 0.1f);
        [SerializeField] private Color healColor = new Color(0.3f, 1f, 0.3f);
        [SerializeField] private Color dodgeColor = new Color(0.7f, 0.7f, 0.7f);

        [Header("Sizes")]
        [SerializeField] private int normalSize = 24;
        [SerializeField] private int critSize = 36;

        private ObjectPool<FloatingText> pool;
        private Transform poolRoot;

        protected override void OnSingletonInit()
        {
            base.OnSingletonInit();

            poolRoot = new GameObject("[FloatingTextPool]").transform;
            poolRoot.SetParent(transform, false);

            if (floatingTextPrefab == null)
            {
                CreateDefaultPrefab();
            }

            if (floatingTextPrefab != null)
            {
                pool = new ObjectPool<FloatingText>(
                    floatingTextPrefab.GetComponent<FloatingText>(),
                    poolRoot, poolSize, 100,
                    OnGetText, OnReturnText);
            }

            // 订阅事件
            EventBus.Instance.Subscribe<FloatingTextEvent>(OnFloatingText);
        }

        private void CreateDefaultPrefab()
        {
            // 创建默认飘字预制体
            GameObject go = new GameObject("FloatingText");
            go.transform.SetParent(poolRoot, false);

            Text text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.raycastTarget = false;

            // 添加浮动文本组件
            FloatingText ft = go.AddComponent<FloatingText>();
            ft.Lifetime = lifetime;
            ft.UpSpeed = upSpeed;
            ft.Gravity = gravity;

            floatingTextPrefab = go;
        }

        private void OnGetText(FloatingText ft)
        {
            ft.gameObject.SetActive(true);
        }

        private void OnReturnText(FloatingText ft)
        {
            ft.gameObject.SetActive(false);
        }

        private void OnFloatingText(FloatingTextEvent evt)
        {
            ShowText(evt.Text, evt.Type, evt.Position);
        }

        /// <summary>
        /// 显示飘字。
        /// </summary>
        public void ShowText(string text, FloatingTextType type, Vector3 worldPosition)
        {
            if (pool == null) return;

            FloatingText ft = pool.Get();
            if (ft == null) return;

            // 设置颜色和大小
            Text uiText = ft.GetComponent<Text>();
            if (uiText != null)
            {
                switch (type)
                {
                    case FloatingTextType.NormalDamage:
                        uiText.color = normalColor;
                        uiText.fontSize = normalSize;
                        break;
                    case FloatingTextType.CritDamage:
                        uiText.color = critColor;
                        uiText.fontSize = critSize;
                        break;
                    case FloatingTextType.Heal:
                        uiText.color = healColor;
                        uiText.fontSize = normalSize;
                        break;
                    case FloatingTextType.Dodge:
                        uiText.color = dodgeColor;
                        uiText.fontSize = normalSize;
                        break;
                    default:
                        uiText.color = normalColor;
                        uiText.fontSize = normalSize;
                        break;
                }
                uiText.text = text;
            }

            // 转换世界坐标到UI坐标
            if (parentCanvas != null && parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
                ft.transform.position = screenPos;
            }
            else if (parentCanvas != null)
            {
                Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentCanvas.transform as RectTransform, screenPos, parentCanvas.worldCamera, out Vector2 localPos);
                ft.transform.localPosition = localPos;
            }

            ft.Init(pool);
        }

        protected override void OnDestroy()
        {
            EventBus.Instance?.Unsubscribe<FloatingTextEvent>(OnFloatingText);
            base.OnDestroy();
        }
    }

    /// <summary>
    /// 飘字行为组件，管理单个飘字的生命周期。
    /// </summary>
    public class FloatingText : MonoBehaviour
    {
        public float Lifetime { get; set; } = 0.8f;
        public float UpSpeed { get; set; } = 3f;
        public float Gravity { get; set; } = -5f;

        private float timer;
        private Vector3 velocity;
        private ObjectPool<FloatingText> pool;
        private Text text;

        void Awake()
        {
            text = GetComponent<Text>();
        }

        public void Init(ObjectPool<FloatingText> pool)
        {
            this.pool = pool;
            timer = Lifetime;
            velocity = new Vector3(Random.Range(-0.5f, 0.5f), UpSpeed, 0f);
        }

        void Update()
        {
            timer -= Time.deltaTime;

            // 移动
            velocity.y += Gravity * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;

            // 淡出
            if (text != null)
            {
                Color c = text.color;
                c.a = Mathf.Clamp01(timer / Lifetime);
                text.color = c;
            }

            if (timer <= 0f)
            {
                if (pool != null)
                    pool.Return(this);
                else
                    gameObject.SetActive(false);
            }
        }
    }
}
