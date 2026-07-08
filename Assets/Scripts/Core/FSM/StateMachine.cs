using System;
using System.Collections.Generic;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 有限状态机实现。
    /// 管理状态注册、切换和生命周期调用。
    /// </summary>
    /// <typeparam name="TState">状态枚举类型</typeparam>
    public class StateMachine<TState> : IStateMachine<TState> where TState : Enum
    {
        private readonly Dictionary<TState, IState<TState>> _states = new Dictionary<TState, IState<TState>>();
        private IState<TState> _currentState;
        private TState _currentStateType;

        /// <summary>当前状态枚举值</summary>
        public TState CurrentState => _currentStateType;

        /// <summary>当前状态实例（可能为null）</summary>
        public IState<TState> CurrentStateInstance => _currentState;

        /// <summary>状态切换回调</summary>
        public event Action<TState, TState> OnStateChanged;

        /// <summary>注册状态</summary>
        public void RegisterState(TState stateType, IState<TState> state)
        {
            if (state == null) return;

            if (_states.ContainsKey(stateType))
            {
                _states[stateType] = state;
            }
            else
            {
                _states.Add(stateType, state);
            }
        }

        /// <summary>获取状态实例</summary>
        public IState<TState> GetState(TState stateType)
        {
            _states.TryGetValue(stateType, out var state);
            return state;
        }

        /// <summary>是否可以切换到目标状态</summary>
        public bool CanTransitionTo(TState targetState)
        {
            if (_currentState != null)
                return _currentState.CanTransitionTo(targetState);
            return true;
        }

        /// <summary>切换状态</summary>
        public bool ChangeState(TState newState)
        {
            if (!_states.TryGetValue(newState, out var newstate))
                return false;

            // 检查是否可以切换
            if (_currentState != null && !_currentState.CanTransitionTo(newState))
                return false;

            var oldState = _currentStateType;

            // 退出旧状态
            _currentState?.Exit();

            // 进入新状态
            _currentStateType = newState;
            _currentState = newstate;
            _currentState.Enter();

            OnStateChanged?.Invoke(oldState, newState);
            return true;
        }

        /// <summary>初始化为指定状态（不触发Exit）</summary>
        public void SetInitialState(TState state)
        {
            if (!_states.TryGetValue(state, out var stateInstance))
                return;

            _currentStateType = state;
            _currentState = stateInstance;
            _currentState.Enter();
            OnStateChanged?.Invoke(default, state);
        }

        /// <summary>每帧更新</summary>
        public void Update(float deltaTime)
        {
            _currentState?.Update(deltaTime);
        }

        /// <summary>物理帧更新</summary>
        public void FixedUpdate(float fixedDeltaTime)
        {
            _currentState?.FixedUpdate(fixedDeltaTime);
        }
    }
}
