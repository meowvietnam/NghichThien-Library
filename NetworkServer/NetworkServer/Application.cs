using System.Collections.Generic;
namespace NetworkServer
{
    public class Application
    {
        public static Application Instance { get; private set; }
        public Application()
        {
            Instance = this;
        }
        private List<IServer> servers = new List<IServer>();
        public T GetServer<T>() where T : IServer
        {
            for (int i = 0; i < servers.Count; i++)
            {
                var server = servers[i];
                if (server is T s)
                {
                    return s;
                }
            }
            return default(T);
        }
        public void AddServer(IServer server)
        {
            servers.Add(server);
        }
        public void RemoveServer(IServer server)
        {
            servers.Remove(server);
        }
        public void RunAll()
        {
            foreach (var server in servers)
            {
                server.Run();
            }
        }
        public void StopAll()
        {
            foreach (var server in servers)
            {
                server.Stop();
            }
        }
    }
}