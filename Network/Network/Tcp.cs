using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Network.Extensions;

namespace Network
{
    public class Tcp<T> : IProtocol<T>
        where T : unmanaged, Enum
    {
        private TcpClient client;
        private NetworkStream stream;
        public bool IsConnected => client != null && client.Connected;
        public IPEndPoint EndPoint { get; private set; }

        private long sendTraffic;
        private long receiveTraffic;

        public long SendTraffic => Interlocked.Read(ref sendTraffic);
        public long ReceiveTraffic => Interlocked.Read(ref receiveTraffic);
        public long Traffic => SendTraffic + ReceiveTraffic;

        public IClient<T> Client { get; private set; }
        private bool isExecutedDisconnect;
        private bool isReading;
        private CancellationTokenSource cts;
        private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);

        public Tcp(TcpClient client)
        {
            SetClient(client);
        }

        private bool SetClient(TcpClient client)
        {
            try
            {
                cts = new CancellationTokenSource();
                this.client = client;
                if (client != null && client.Client != null && client.Connected)
                {
                    EndPoint = client.Client.RemoteEndPoint as IPEndPoint;
                    stream = client.GetStream();
                    return true;
                }
            }
            catch
            {
            }
            
            return false;
        }

        public void StartRead()
        {
            if (stream == null)
            {
                Disconnect();
                return;
            }

            isExecutedDisconnect = false;
            Client.OnConnected(this);
            isReading = true;
            _ = ReadLoop();
        }

        public void StopRead()
        {
            isReading = false;
            cts?.Cancel();
        }

        protected virtual void OnReconected()
        {
            
        }
        public void Reconnect(Tcp<T> newSession)
        {
            newSession.StopRead();
            stream?.Dispose();
            client?.Dispose();
            
            if (SetClient(newSession.client))
            {
                isExecutedDisconnect = false;
                isReading = true;
                _ = ReadLoop();
                OnReconected();
            }
            else
            {
                Disconnect();
            }
        }

        private async Task ReadLoop()
        {
            var headerBuffer = new byte[Utils.SizeOf<Header<T>>()];
            while (IsConnected && isReading)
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
                    Interlocked.Add(ref receiveTraffic, headerBuffer.Length + data.Length);
                    reader = new Reader(data);
                    var message = new Message<T>(header.Tag, reader, this);
                    Client.OnMessage(message);
                }
                catch (OperationCanceledException)
                {
                    return;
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
                    Client?.OnError(this, ex);
                }
            }
        }

        private async Task ReadFullAsync(byte[] buffer, int size)
        {
            int offset = 0;
            while (offset < size)
            {
                int r = await stream.ReadAsync(buffer, offset, size - offset, cts.Token);
                if (r == 0) throw new IOException("Disconnected");
                offset += r;
            }
        }

        public async Task SendAsync(byte[] data)
        {
            await sendLock.WaitAsync();
            try
            {
                if (stream == null)
                {
                    Disconnect();
                    return;
                }

                await stream.WriteAsync(data, cts.Token);
                Interlocked.Add(ref sendTraffic, data.Length);
            }
            catch (OperationCanceledException)
            {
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
                Client?.OnError(this, ex);
            }
            finally
            {
                sendLock.Release();
            }
        }

        public void Send(Span<byte> data)
        {
            _ = SendAsync(data.ToArray());
        }

        public void Disconnect()
        {
            if (isExecutedDisconnect)
            {
                return;
            }

            isExecutedDisconnect = true;
            stream?.Dispose();
            client?.Dispose();
            Client?.OnDisconnected(this);
        }

        void IRequester<T>.AddRequest(T tag, Action<IReader> response, int timeoutMilliseconds,  Action<Exception> onError)
        {
            Client.AddRequest(this, tag, response, timeoutMilliseconds, onError);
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