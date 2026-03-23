using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Network.Extensions;

namespace Network
{
    public class Tcp<T> : IProtocol<T>
        where T: unmanaged, Enum
    {
        private TcpClient client;
        private NetworkStream stream;
        public bool IsConnected => client.Connected;
        public IPEndPoint EndPoint { get; private set; }
        public long Traffic { get; private set; }
        public IClient<T> Client { get; private set; }
        private bool isExecutedDisconnect;
        public Tcp(TcpClient client)
        {
            this.client = client;
            EndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            stream = client.GetStream();
        }

        public void StartRead()
        {
            isExecutedDisconnect = false;
            Client.OnConnected(this);
            _ = ReadLoop();
        }
        private async Task ReadLoop()
        {
            var headerBuffer = new byte[Utils.SizeOf<Header<T>>()];
            while (IsConnected)
            {
                try
                {
                    await ReadFullAsync(headerBuffer, headerBuffer.Length);
                    var reader = new Reader(headerBuffer);
                    var header = reader.Read<Header<T>>();
                    if (!Client.ValidatePacketSize(header.Length))
                    {
                        throw new InvalidPacketSizeException();
                    }
                    var data = new byte[header.Length];
                    await ReadFullAsync(data, data.Length);
                    Traffic += headerBuffer.Length + data.Length;
                    reader = new Reader(data);
                    var message = new Message<T>(header.Tag, reader, this);
                    Client.OnMessage(message);
                }
                catch (SocketException)
                {
                    Disconnect();
                    return;
                }
                catch (IOException)
                {
                    Disconnect();
                    return;
                }
                catch (ObjectDisposedException)
                {
                    Disconnect();
                    return;
                }
                catch (Exception ex)
                {
                    Client.OnError(this, ex);
                }
            }
        }
        private async Task ReadFullAsync(byte[] buffer, int size)
        {
            int offset = 0;
            while (offset < size)
            {
                int r = await stream.ReadAsync(buffer, offset, size - offset);
                if (r == 0) throw new IOException("Disconnected");
                offset += r;
            }
        }
        public void Send(Span<byte> data)
        {
            try
            {
                stream.Write(data);
                Traffic += data.Length;
            }
            catch (SocketException)
            {
                Disconnect();
            }
            catch (IOException)
            {
                Disconnect();
            }
            catch (ObjectDisposedException)
            {
                Disconnect();
            }
            catch (Exception ex)
            {
                Client.OnError(this, ex);
            }
        }
        public void Disconnect()
        {
            if (isExecutedDisconnect)
            {
                return;
            }
            isExecutedDisconnect = true;
            stream.Dispose();
            client.Dispose();
            Client.OnDisconnected(this);
        }
        void IRequester<T>.AddRequest(T tag, Action<IReader> response, int timeoutMilliseconds)
        {
            Client.AddRequest(this, tag, response, timeoutMilliseconds);
        }
        void IProtocol<T>.OnAddTo(IClient<T> client)
        {
            Client = client;
        }
        void IProtocol<T>.OnRemove(IClient<T> client)
        {
            Client = null;
        }
    }
}