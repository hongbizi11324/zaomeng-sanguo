using System;
using System.Collections.Generic;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 事件总线接口，提供发布/订阅模式的事件通信。
    /// </summary>
    public interface IEventBus
    {
        /// <summary>订阅事件</summary>
        void Subscribe<T>(Action<T> handler) where T : GameEvent;

        /// <summary>取消订阅</summary>
        void Unsubscribe<T>(Action<T> handler) where T : GameEvent;

        /// <summary>发布事件</summary>
        void Publish<T>(T evt) where T : GameEvent;

        /// <summary>清空所有订阅</summary>
        void ClearAll();
    }
}
