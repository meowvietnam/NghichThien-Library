using System;

namespace Network
{
    public class Request<T> where T : unmanaged,Enum
    {
        public T Tag { get; private set; }
        public Action<IReader> Response { get; private set; }
        public Request(T tag, Action<IReader> response)
        {
            Tag = tag;
            Response = response;
        }
        public void Invoke(IReader reader)
        {
            Response(reader);
        }
    }
}
