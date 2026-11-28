using System;
using System.Collections.Generic;
using UniFoundation.Scripts.Core.Interface;
using UnityEngine.PlayerLoop;

namespace UniFoundation.Scripts.Core.EventBus
{
    public class EventContainer<T> : IEventContainer
    {
        private readonly List<Action<T>> actions = new();

        public bool IsEmpty => actions.Count == 0;

        public void Subscribe(Action<T> callback)
        {
            actions.Add(callback);
        }

        public void UnSubscribe(Action<T> callback)
        {
            actions.Remove(callback);
        }
        
        public void Publish(T domain)
        {
            foreach (var call in actions)
            {
                call?.Invoke(domain);
            }
        }
    }
}