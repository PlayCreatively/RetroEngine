using System;

namespace RetroEngine;

public class Event<T>
{
    event Action<T>? Delegate;

    public void Subscribe(Action<T> action) => Delegate += action;
    public void Unsubscribe(Action<T> action) => Delegate -= action;
    public void Invoke(T value) => Delegate?.Invoke(value);


}
