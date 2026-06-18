using System;

namespace Network
{
    public abstract class BaseMessageController<T> : IMessageController<T>
        where T : unmanaged, Enum
    {
        private IMessageControllerRouter<T> router;

        protected BaseMessageController()
        {
            // ReSharper disable once VirtualMemberCallInConstructor
            router = UseRouter();
        }
        public abstract ISender<T> GetSender();
        protected abstract IMessageControllerRouter<T> UseRouter();

        protected IMessageControllerRouter<T> UseNormalRouter(HandleMethod<T>[] args)
        {
            return new MessageControllerRouter<T>(this, args);
        }

        protected IMessageControllerRouter<T> UseReflectionRouter()
        {
            return new ReflectionMessageControllerRouter<T>(this);
        }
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
