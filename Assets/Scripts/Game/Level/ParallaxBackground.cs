using UnityEngine;

namespace ZaoMengSanGuo.Game
{
    /// <summary>
    /// 视差滚动背景，支持多层背景不同速度移动。
    /// </summary>
    public class ParallaxBackground : MonoBehaviour
    {
        [System.Serializable]
        public class ParallaxLayer
        {
            public Transform layerTransform;
            public float parallaxSpeed = 0.5f;
            public float length = 20f;
            public bool repeatHorizontal = true;

            [HideInInspector]
            public Vector3 startPosition;
        }

        [SerializeField] private Transform camera;
        [SerializeField] private ParallaxLayer[] layers;
        [SerializeField] private float smoothTime = 0.3f;

        private Vector3 lastCameraPosition;
        private Vector3 velocity = Vector3.zero;

        void Start()
        {
            if (camera == null)
                camera = Camera.main.transform;

            lastCameraPosition = camera.position;

            for (int i = 0; i < layers.Length; i++)
            {
                if (layers[i].layerTransform != null)
                    layers[i].startPosition = layers[i].layerTransform.position;
            }
        }

        void LateUpdate()
        {
            if (camera == null) return;

            Vector3 delta = camera.position - lastCameraPosition;

            for (int i = 0; i < layers.Length; i++)
            {
                var layer = layers[i];
                if (layer.layerTransform == null) continue;

                // 视差移动
                Vector3 targetPos = layer.layerTransform.position;
                targetPos.x += delta.x * layer.parallaxSpeed;
                layer.layerTransform.position = targetPos;

                // 水平循环
                if (layer.repeatHorizontal && layer.length > 0f)
                {
                    float dist = camera.position.x - layer.startPosition.x;
                    if (dist > layer.length)
                    {
                        Vector3 pos = layer.layerTransform.position;
                        pos.x -= layer.length;
                        layer.layerTransform.position = pos;
                        layer.startPosition.x -= layer.length;
                    }
                    else if (dist < -layer.length)
                    {
                        Vector3 pos = layer.layerTransform.position;
                        pos.x += layer.length;
                        layer.layerTransform.position = pos;
                        layer.startPosition.x += layer.length;
                    }
                }
            }

            lastCameraPosition = camera.position;
        }
    }
}
