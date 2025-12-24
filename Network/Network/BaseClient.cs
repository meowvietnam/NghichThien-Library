using System;
using System.Collections.Generic;

namespace Network
{
    public class BaseClient<TTag> : IClient<TTag>
        where TTag : unmanaged, Enum
    {
        private List<IProtocol<TTag>> protocols = new List<IProtocol<TTag>>();
        private List<IMessageModule<TTag>> modules = new List<IMessageModule<TTag>>();
        private List<Request<TTag>> requests = new List<Request<TTag>>();
        protected List<IProtocol<TTag>> Protocols => protocols;
        protected List<IMessageModule<TTag>> Modules => modules;
        protected List<Request<TTag>> Requests => requests;
        public void AddRequest(IProtocol<TTag> protocol, TTag tag, Action<IReader> response)
        {
            var request = new Request<TTag>(tag,response);
            requests.Add(request);
        }
        protected virtual void OnConnected(IProtocol<TTag> protocol)
        {
        }
        void IClient<TTag>.OnConnected(IProtocol<TTag> protocol)
        {
            OnConnected(protocol);
        }
        protected virtual void OnDisconnected(IProtocol<TTag> protocol)
        {
        }
        void IClient<TTag>.OnDisconnected(IProtocol<TTag> protocol)
        {
            OnDisconnected(protocol);
        }
        protected virtual void OnError(IProtocol<TTag> protocol,Exception ex) 
        { 
        }
        void IClient<TTag>.OnError(IProtocol<TTag> protocol, Exception ex)
        {
            OnError(protocol, ex);
        }
        protected virtual void HandleMessage(Message<TTag> message)
        {
        }
        void IClient<TTag>.OnMessage(Message<TTag> message)
        {
            for(int i=0;i<requests.Count;i++)
            {
                var request = requests[i];
                if(EqualityComparer<TTag>.Default.Equals(message.Tag,request.Tag))
                {
                    requests.RemoveAt(i);
                    request.Invoke(message.Reader);
                }
            }
            for (int i = 0; i < modules.Count; i++)
            {
                var module = modules[i];
                module.HandleMessage(message);
            }
            HandleMessage(message);
        }
        public void AddProtocol(IProtocol<TTag> protocol)
        {
            protocols.Add(protocol);
            protocol.OnAddTo(this);
        }
        public void RemoveProtocol(IProtocol<TTag> protocol)
        {
            protocols.Remove(protocol);
            protocol.OnRemove(this);
        }
        public TP GetProtocol<TP>() where TP : IProtocol<TTag>
        {
            foreach (var protocol in protocols)
            {
                if (protocol is TP p)
                {
                    return p;
                }
            }
            return default(TP);
        }
        public void RemoveProtocol<TP>() where TP : IProtocol<TTag>
        {
            for (int i = 0; i < protocols.Count; i++)
            {
                var protocol = protocols[i];
                if(protocol is TP)
                {
                    protocols.RemoveAt(i);
                    protocol.OnRemove(this);
                    return;
                } 
            }
        }
        public void AddModule(IMessageModule<TTag> module)
        {
            modules.Add(module);
            module.OnAddTo(this);
        }

        public void RemoveModule(IMessageModule<TTag> module)
        {
            modules.Remove(module);
            module.OnRemove(this);
        }

        public void RemoveModule<TM>() where TM : IMessageModule<TTag>
        {
            for (int i = 0; i < modules.Count; i++)
            {
                var module = modules[i];
                if(module is TM)
                {
                    modules.RemoveAt(i);
                    module.OnRemove(this);
                    return;
                }
            }
        }
        public TM GetModule<TM>() where TM : IMessageModule<TTag>
        {
            for (int i = 0; i < modules.Count; i++)
            {
                var module = modules[i];
                if (module is TM m)
                {
                    return m;
                }
            }
            return default(TM);
        }
    }
}