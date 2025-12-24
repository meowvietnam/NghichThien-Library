using System;
using System.Linq;

public interface IStaticMessageHandler<T> : IMessageHandler<T>
    where T:unmanaged,Enum
{
    T[] HandleTag { get; }
    bool IsHandleTag(T tag)
    {
        return HandleTag.Contains(tag);
    }
}