using System;
using System.Collections.Generic;
using UnityEngine;

public class CinemaStateMachine
{
    public IState Current { get; private set; }
    public event Action<IState> OnStateChanged;

    private readonly Dictionary<Type, IState> states = new();

    public void Register(IState state)
    {
        if (state != null) states[state.GetType()] = state;
    }

    public T Get<T>() where T : IState =>
        states.TryGetValue(typeof(T), out var s) ? (T)s : default;

    public void ChangeState(IState next)
    {
        if (next == null || next == Current) return;
        Current?.Exit();
        Current = next;
        Current.Enter();
        OnStateChanged?.Invoke(Current);
    }

    public void ChangeState<T>() where T : IState
    {
        if (states.TryGetValue(typeof(T), out var s)) ChangeState(s);
        else Debug.LogError($"State {typeof(T).Name} not registered!");
    }

    public IState Get(System.Type stateType)
    {
        return states.TryGetValue(stateType, out var s) ? s : null;
    }

    public void Tick(float dt) => Current?.Tick(dt);
}