using System;

public interface IReceiver<T>
    where T: unmanaged, Enum
{
    void OnMessage(T tag, IReader reader);
}
