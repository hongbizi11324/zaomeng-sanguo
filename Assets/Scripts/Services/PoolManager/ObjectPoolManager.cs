using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 对象池管理器，统一管理所有GameObject对象池。
    /// 使用方式：ObjectPoolManager.Instance.GetPool("Effect").Get()
    /// </summary>
    public class ObjectPoolManager : Singleton<ObjectPoolManager>
    {
        private readonly Dictionary<string, object> _pools = new Dictionary<string, object>();
        private Transform _poolRoot;

        protected override void OnSingletonInit()
        {
            _poolRoot = new GameObject("[PoolRoot]").transform;
            _poolRoot.SetParent(transform, false);
        }

        /// <summary>创建对象池</summary>
        public ObjectPool<T> CreatePool<T>(string poolName, T prefab, int preloadCount = 0, int maxSize = 100)
            where T : Component
        {
            if (_pools.ContainsKey(poolName))
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{poolName}' already exists.");
                return _pools[poolName] as ObjectPool<T>;
            }

            var parent = new GameObject($"Pool_{poolName}").transform;
            parent.SetParent(_poolRoot, false);

            var pool = new ObjectPool<T>(prefab, parent, preloadCount, maxSize);
            _pools[poolName] = pool;
            return pool;
        }

        /// <summary>获取对象池</summary>
        public ObjectPool<T> GetPool<T>(string poolName) where T : Component
        {
            if (_pools.TryGetValue(poolName, out var pool))
                return pool as ObjectPool<T>;
            return null;
        }

        /// <summary>从池中取出对象</summary>
        public T Spawn<T>(string poolName) where T : Component
        {
            var pool = GetPool<T>(poolName);
            if (pool == null)
            {
                Debug.LogError($"[ObjectPoolManager] Pool '{poolName}' not found or type mismatch.");
                return null;
            }
            return pool.Get();
        }

        /// <summary>将对象归还池中</summary>
        public void Despawn<T>(string poolName, T obj) where T : Component
        {
            var pool = GetPool<T>(poolName);
            if (pool == null)
            {
                Debug.LogWarning($"[ObjectPoolManager] Pool '{poolName}' not found, destroying object.");
                if (obj != null) Destroy(obj.gameObject);
                return;
            }
            pool.Return(obj);
        }

        /// <summary>清空指定池</summary>
        public void ClearPool(string poolName)
        {
            if (_pools.TryGetValue(poolName, out var pool))
            {
                var clearMethod = pool.GetType().GetMethod("Clear");
                clearMethod?.Invoke(pool, null);
            }
        }

        /// <summary>清空所有池</summary>
        public void ClearAll()
        {
            foreach (var kvp in _pools)
            {
                var clearMethod = kvp.Value.GetType().GetMethod("Clear");
                clearMethod?.Invoke(kvp.Value, null);
            }
        }
    }
}
