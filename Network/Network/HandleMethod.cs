using System;

namespace Network
{
    public class HandleMethod<T>
        where T : unmanaged, Enum
    {
        public Func<IReader, ISendActionResult> Method { get; private set; }
        public T Tag { get; private set; }

        public HandleMethod(T tag, Func<IReader, ISendActionResult> method)
        {
            this.Tag = tag;
            this.Method = method;
        }
    }
}