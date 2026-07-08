using System;

namespace ZaoMengSanGuo.Core
{
    /// <summary>
    /// 状态接口，每个状态需实现Enter/Update/FixedUpdate/Exit。
    /// </summary>
    public interface IState<TState> where TState : Enum
    {
        /// <summary>状态进入时调用</summary>
        void Enter();

        /// <summary>每帧更新</summary>
        void Update(float deltaTime);

        /// <summary>物理帧更新</summary>
        void FixedUpdate(float fixedDeltaTime);

        /// <summary>状态退出时调用</summary>
        void Exit();

        /// <summary>是否可以切换到目标状态</summary>
        bool CanTransitionTo(TState targetState);
    }

    /// <summary>
    /// 状态机接口。
    /// </summary>
    /// <typeparam name="TState">状态枚举类型</typeparam>
    public interface IStateMachine<TState> where TState : Enum
    {
        /// <summary>当前状态</summary>
        TState CurrentState { get; }

        /// <summary>切换状态</summary>
        bool ChangeState(TState newState);

        /// <summary>是否可以切换到目标状态</summary>
        bool CanTransitionTo(TState targetState);

        /// <summary>每帧更新</summary>
        void Update(float deltaTime);

        /// <summary>物理帧更新</summary>
        void FixedUpdate(float fixedDeltaTime);

        /// <summary>注册状态</summary>
        void RegisterState(TState stateType, IState<TState> state);

        /// <summary>获取状态实例</summary>
        IState<TState> GetState(TState stateType);
    }
}
