using System;

namespace Network
{
    public abstract class BaseMessageController<T> : IMessageController<T>
        where T : unmanaged, Enum
    {
        private IMessageControllerRouter<T> router;

        public BaseMessageController()
        {
            router = Use();
        }
        public abstract ISender<T> GetSender();
        public abstract IMessageControllerRouter<T> Use();
        public ISendActionResult Handle(Message<T> message)
        {
            return router.Handle(message);
        }
        public virtual void OnEnter()
        {
        }
        public virtual void OnDisconnect(IProtocol<T> protocol)
        {
        }
        public virtual void OnLeave()
        {
        }
    }
}
