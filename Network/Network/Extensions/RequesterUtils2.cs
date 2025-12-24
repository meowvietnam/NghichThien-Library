using System;
using System.Collections.Generic;
public static class RequesterUtils2
{
    public static void Request<T, V>(this IRequester<T> @this, T tag, V body, Action<IReader> response)
    where T : unmanaged, Enum
    where V : IMemorySerializable<V>,new()
    {
        @this.AddRequest(tag, response);
        @this.Send(tag, body);
    }
    public static void Request<T, V>(this IRequester<T> @this, T tag, IEnumerable<V> body, Action<IReader> response)
        where T : unmanaged, Enum
        where V : IMemorySerializable<V>, new()
    {
        @this.AddRequest(tag, response);
        @this.Send(tag, body);
    }
}