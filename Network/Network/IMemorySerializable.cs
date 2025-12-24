namespace Network
{
    public interface IMemorySerializable<T> where T : IMemorySerializable<T>, new()
    {
        public int ByteSize();
        public void Serialize(IWriter writer);
        public void Deserialize(IReader reader, ref T value);
    }
}
