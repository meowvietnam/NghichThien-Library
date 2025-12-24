using System;

public interface IMessageHandler<T> where T: unmanaged,Enum
{
    void OnEnter();
    void Handle(Message<T> message);
    void OnLeave();
}
