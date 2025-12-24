using System;
using System.Collections.Generic;

namespace Network
{
    public class CoreMessageHandler<T> : IMessageModule<T>
        where T : unmanaged, Enum
    {
        public IClient<T> Client { get;private set; }
        private List<ICoreMessageHandler<T>> handlers = new List<ICoreMessageHandler<T>>();
        private Queue<ICoreMessageHandler<T>> removeList = new Queue<ICoreMessageHandler<T>>();
        private void HandleRemove()
        {
            while (removeList.Count > 0)
            {
                var handler = removeList.Dequeue();
                handlers.Remove(handler);
            }
        }
        void IMessageModule<T>.HandleMessage(Message<T> message)
        {
            HandleRemove();
            var tag = message.Tag;
            for (int i = 0; i < handlers.Count; i++)
            {
                var handler = handlers[i];
                if(handler.IsHandleTag(tag))
                {
                    handler.Handle(message);
                    return;
                }
            }
        }
        public void AddHandler(ICoreMessageHandler<T> handler)
        {
            handlers.Add(handler);
            handler.OnEnter();
        }
        public void RemoveHandler(ICoreMessageHandler<T> handler)
        {
            removeList.Enqueue(handler);
            handler.OnLeave();
        }
        public void RemoveHandler<H>() where H : ICoreMessageHandler<T>
        {
            for (int i = 0; i < handlers.Count; i++)
            {
                var handler = handlers[i];
                if (handler is H)
                {
                    if (removeList.Contains(handler)) continue;
                    removeList.Enqueue(handler);
                    return;
                }
            }
        }
        void IMessageModule<T>.OnAddTo(IClient<T> client)
        {
            Client = client;
        }
        void IMessageModule<T>.OnRemove(IClient<T> client)
        {
            Client = null;
        }
    }
}
