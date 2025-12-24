using System;

public interface IMessageState<TTag,TState> : IMessageHandler<TTag>
    where TTag : unmanaged,Enum
    where TState : unmanaged,Enum
{
    TState State { get; }
}