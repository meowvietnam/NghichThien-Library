using System;

public interface ISender<T>
    where T: unmanaged,Enum
{
    void Send(Span<byte> data);
}