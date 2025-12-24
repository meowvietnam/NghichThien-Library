using System;
using System.Collections.Generic;

namespace Network.Extensions
{
    public static class RequesterUtils1
    {
        public static void Request<T>(this IRequester<T> @this, T tag, Action<IReader> response)
            where T : unmanaged, Enum
        {
            @this.AddRequest(tag, response);
            @this.Send(tag);
        }
        public static void Request<T>(this IRequester<T> @this, T tag, string body, Action<IReader> response)
            where T : unmanaged, Enum
        {
            @this.AddRequest(tag, response);
            @this.Send(tag, body);
        }
        public static void Request<T>(this IRequester<T> @this, T tag, IEnumerable<string> body, Action<IReader> response)
            where T : unmanaged, Enum
        {
            @this.AddRequest(tag, response);
            @this.Send(tag, body);
        }
        public static void Request<T, V>(this IRequester<T> @this, T tag, V body, Action<IReader> response)
            where T : unmanaged, Enum
            where V : unmanaged
        {
            @this.AddRequest(tag, response);
            @this.Send(tag, body);
        }
        public static void Request<T, V>(this IRequester<T> @this, T tag, IEnumerable<V> body, Action<IReader> response)
            where T : unmanaged, Enum
            where V : unmanaged
        {
            @this.AddRequest(tag, response);
            @this.Send(tag, body);
        }
    }
}