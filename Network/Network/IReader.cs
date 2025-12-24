using System;

public interface IReader
{
    Span<byte> GetNext(int length);
}

