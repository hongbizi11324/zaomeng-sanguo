using UnityEngine;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 受击判定框，挂在角色身体上，一直存在。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class HurtboxController : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour ownerComponent;
        private ICharacter owner;
        private Collider2D hurtboxCollider;

        public ICharacter Owner => owner;

        void Awake()
        {
            hurtboxCollider = GetComponent<Collider2D>();
            hurtboxCollider.isTrigger = true;
        }

        void Start()
        {
            // 自动获取Owner
            if (owner == null && ownerComponent != null)
            {
                owner = ownerComponent as ICharacter;
            }
            if (owner == null)
            {
                owner = GetComponentInParent<ICharacter>();
            }
        }

        /// <summary>
        /// 手动设置Owner。
        /// </summary>
        public void SetOwner(ICharacter character)
        {
            owner = character;
        }
    }
}
