    using System;
    using System.Collections.Generic;
    using UniFoundation.Scripts.Core.Interface;
    using Unity.Properties;

    namespace UniFoundation.Scripts.Core.EventBus
    {
        /// <summary>
        /// 인스턴스를 새로 만들어서 작동시키세요
        /// </summary>
        /// <typeparam name="TDomain"></typeparam>
        public class EventBus<TDomain> : IEventBus  
            where TDomain : DomainBase
        {
            private readonly Dictionary<Type, IEventContainer> events = new();
            private readonly Dictionary<Type, Delegate> requests = new();

            #region EventBus

            public void Subscribe<T>(Action<T> callback) where T : TDomain
            {
                var type = typeof(T);

                if (!events.TryGetValue(type, out var exist))
                {
                    exist = new EventContainer<Type>();
                    events.Add(type, exist);
                }
                
                ((EventContainer<T>)exist).Subscribe(callback);
            }

            public void UnSubscribe<T>(Action<T> callback) where T : TDomain
            {
                var type = typeof(T);

                if (events.TryGetValue(type, out var exist) == false)
                    return;

                ((EventContainer<T>)exist).UnSubscribe(callback);

                if (exist.IsEmpty)
                    events.Remove(type);
            }

            public void Publish<T>(T domain) where T : TDomain
            {
                var type = typeof(T);
                
                if (events.TryGetValue(type, out var exist))
                {
                    ((EventContainer<T>)exist).Publish(domain);
                }
            }
            
            public bool TrySubscribe<T>(Action<T> callback) where T : TDomain
            {
                var type = typeof(T);

                if (!events.TryGetValue(type, out var exist))
                {
                    exist = new EventContainer<Type>();
                    events.Add(type, exist);
                }
                else return false;
                
                ((EventContainer<T>)exist).Subscribe(callback);
                return true;
            }

            public bool TryPublish<T>(T domain) where T : TDomain
            {
                var type = typeof(T);

                if (events.TryGetValue(type, out var exist))
                {
                    ((EventContainer<T>)exist).Publish(domain);
                }
                else return false;

                return true;
            }

            #endregion

            #region RequestBus

            public virtual void Register<T, TResult>(Func<T, TResult> handler) where T : TDomain
            {
                var type = typeof(T);

                if (!requests.TryAdd(type, handler))
                    throw new InvalidOperationException("이미 등록된 리퀘스트입니다!");
            }
            
            public virtual void UnRegister<T>() where T : TDomain
            {
                var type = typeof(T);

                requests.Remove(type);
            }

            public virtual TResult Request<T, TResult>(T req) where T : TDomain
            {
                var type = typeof(T);

                var exist = requests.TryGetValue(type, out var request);

                if (request is Func<T, TResult> handler)
                    return handler.Invoke(req);

                throw new InvalidOperationException("요청한 처리자가 없거나 타입이 일치하지 않습니다.");
            }
            
            public virtual bool TryRegister<T, TResult>(Func<T, TResult> handler) where T : TDomain
            {
                var type = typeof(T);

                return requests.TryAdd(type, handler);
            }
            
            public virtual TResult TryRequest<T, TResult>(T req, out bool isSuccess) where T : TDomain
            {
                var type = typeof(T);

                isSuccess = requests.TryGetValue(type, out var request);

                if (request is Func<T, TResult> handler)
                    return handler.Invoke(req);
                
                throw new InvalidOperationException("요청한 처리자가 없거나 타입이 일치하지 않습니다.");
            }

            #endregion
        }
    }