using System;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 对象池接口。
    /// </summary>
    /// <typeparam name="T">池化对象类型</typeparam>
    public interface IObjectPool<T> where T : class
    {
        /// <summary>从池中取出对象</summary>
        T Get();

        /// <summary>将对象归还池中</summary>
        void Return(T obj);

        /// <summary>预加载对象</summary>
        void Preload(int count);

        /// <summary>清空池</summary>
        void Clear();

        /// <summary>当前池中可用对象数量</summary>
        int Count { get; }

        /// <summary>当前活跃对象数量</summary>
        int ActiveCount { get; }
    }
}
