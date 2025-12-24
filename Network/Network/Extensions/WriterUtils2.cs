using System.Collections.Generic;
using System.Linq;

namespace Network.Extensions
{
    public static class WriterUtils2
    {
        public static void Write<T>(this IWriter @this, T value) where T : IMemorySerializable<T>, new()
        {
            value.Serialize(@this);
        }
        public static void WriteArray<T>(this IWriter @this, IEnumerable<T> values) where T : IMemorySerializable<T>, new()
        {
            var len = values.Count();
            @this.WriteLen(len);
            foreach (var item in values)
            {
                @this.Write(item);
            }
        }
    }
}
