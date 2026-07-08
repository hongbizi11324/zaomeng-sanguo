using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 泛型对象池，适用于GameObject池化。
    /// 使用Stack作为底层存储，Get/Return均为O(1)。
    /// </summary>
    public class ObjectPool<T> : IObjectPool<T> where T : Component
    {
        private readonly Stack<T> _pool;
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onReturn;
        private int _activeCount;
        private readonly int _maxSize;

        /// <summary>当前池中可用对象数量</summary>
        public int Count => _pool.Count;

        /// <summary>当前活跃对象数量</summary>
        public int ActiveCount => _activeCount;

        /// <param name="prefab">预制体</param>
        /// <param name="parent">父节点</param>
        /// <param name="preloadCount">预加载数量</param>
        /// <param name="maxSize">最大池大小（超出后Return会销毁）</param>
        /// <param name="onGet">取出时的回调</param>
        /// <param name="onReturn">归还时的回调</param>
        public ObjectPool(T prefab, Transform parent = null, int preloadCount = 0, int maxSize = 100,
            Action<T> onGet = null, Action<T> onReturn = null)
        {
            _prefab = prefab;
            _parent = parent;
            _maxSize = maxSize;
            _onGet = onGet;
            _onReturn = onReturn;
            _pool = new Stack<T>(preloadCount);
            Preload(preloadCount);
        }

        /// <summary>从池中取出对象</summary>
        public T Get()
        {
            T obj;
            if (_pool.Count > 0)
            {
                obj = _pool.Pop();
            }
            else
            {
                obj = UnityEngine.Object.Instantiate(_prefab, _parent);
            }

            obj.gameObject.SetActive(true);
            _activeCount++;
            _onGet?.Invoke(obj);
            return obj;
        }

        /// <summary>将对象归还池中</summary>
        public void Return(T obj)
        {
            if (obj == null) return;

            if (_pool.Count >= _maxSize)
            {
                UnityEngine.Object.Destroy(obj.gameObject);
                _activeCount--;
                return;
            }

            obj.gameObject.SetActive(false);
            obj.transform.SetParent(_parent, false);
            _onReturn?.Invoke(obj);
            _pool.Push(obj);
            _activeCount--;
        }

        /// <summary>预加载对象</summary>
        public void Preload(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var obj = UnityEngine.Object.Instantiate(_prefab, _parent);
                obj.gameObject.SetActive(false);
                _pool.Push(obj);
            }
        }

        /// <summary>清空池（销毁所有缓存对象）</summary>
        public void Clear()
        {
            while (_pool.Count > 0)
            {
                var obj = _pool.Pop();
                if (obj != null)
                    UnityEngine.Object.Destroy(obj.gameObject);
            }
            _activeCount = 0;
        }
    }
}
