using System;
using System.Collections.Generic;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 事件总线实现。基于Dictionary&lt;Type, Delegate&gt;管理订阅。
    /// 使用方式：EventBus.Instance.Publish / Subscribe / Unsubscribe
    /// </summary>
    public class EventBus : Singleton<EventBus>, IEventBus
    {
        private readonly Dictionary<Type, Delegate> _handlers = new Dictionary<Type, Delegate>();

        /// <summary>订阅事件</summary>
        public void Subscribe<T>(Action<T> handler) where T : GameEvent
        {
            if (handler == null) return;

            var type = typeof(T);
            if (_handlers.TryGetValue(type, out var existing))
                _handlers[type] = Delegate.Combine(existing, handler);
            else
                _handlers[type] = handler;
        }

        /// <summary>取消订阅</summary>
        public void Unsubscribe<T>(Action<T> handler) where T : GameEvent
        {
            if (handler == null) return;

            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var existing)) return;

            var newHandler = Delegate.Remove(existing, handler);
            if (newHandler == null)
                _handlers.Remove(type);
            else
                _handlers[type] = newHandler;
        }

        /// <summary>发布事件，通知所有订阅者</summary>
        public void Publish<T>(T evt) where T : GameEvent
        {
            if (evt == null) return;

            var type = typeof(T);
            if (_handlers.TryGetValue(type, out var existing))
            {
                // 复制引用，防止回调中Unsubscribe导致枚举异常
                if (existing is Action<T> action)
                {
                    var invocationList = action.GetInvocationList();
                    foreach (var del in invocationList)
                    {
                        try
                        {
                            (del as Action<T>)?.Invoke(evt);
                        }
                        catch (Exception e)
                        {
                            UnityEngine.Debug.LogError($"[EventBus] Publish<{type.Name}> 异常: {e}");
                        }
                    }
                }
            }
        }

        /// <summary>清空所有订阅</summary>
        public void ClearAll()
        {
            _handlers.Clear();
        }
    }
}
