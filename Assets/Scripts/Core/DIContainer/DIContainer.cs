using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Core.DIContainer.Data;
using UniFoundation.Scripts.Shared;
using UniFoundation.Scripts.Shared.Managers;
using UnityEngine;
using Object = System.Object;

namespace Core.DIContainer
{
    public sealed class DIContainer
    {
        private readonly Dictionary<Type, Registration> registerd = new();


        #region Build

        public bool Build()
        {
            if (Validate())
            {
                Inject();
            }
            else return false;

            return true;
        }

        bool Validate()
        {
            bool isSuccess = true;
            foreach (var registration in registerd.Values)
            {
                foreach (var param in registration.Params)
                {
                    if (!registerd.ContainsKey(param.ParameterType))
                    {
                        Debug.LogWarning($"{param.ParameterType}을 찾지 못했습니다");
                        isSuccess = false;
                    }
                }
            }

            return isSuccess;
        }

        bool Resolve<T>(out Registration value)
        {
            var type = typeof(T);

            if (registerd.TryGetValue(type, out var registration))
            {
                value = registration;
                return true;
            }

            value = null;
            return false;
        }

        void Inject()
        {
            foreach (var registration in registerd.Values)
            {
                var parameters = registration.Params;
                var arguments = new object[parameters.Length];

                for (int i = 0; i < parameters.Length; i++)
                {
                    var type = parameters[i].ParameterType;

                    arguments[i] = registerd[type].Instance;
                }

                registration.Method?.Invoke(
                    registration.Instance,
                    arguments
                );
            }
        }

        #endregion

        public bool TryRegister<T>(T instance)
        {
            if (instance == null)
                return false;

            var type = typeof(T);

            if (registerd.ContainsKey(type))
                return false;

            MethodInfo injectMethod = null;

            // 메서드 서치
            // 나중에 필터링 할거면 BindingAttributes
            var methods = instance.GetType().GetMethods();

            foreach (var method in methods)
            {
                // [Inject] Attribute가 정의되어있지 않으면 다음걸로 넘김
                if (!method.IsDefined(typeof(InjectAttribute), true))
                    continue;

                // 주입된 메서드가 이미 존재하면 실패로 반환
                if (injectMethod != null)
                    return false;

                injectMethod = method;
            }

            return registerd.TryAdd(type, new Registration
            {
                Instance = instance,
                Method = injectMethod,
                Params = injectMethod?.GetParameters()
                         ?? Array.Empty<ParameterInfo>()
            });
        }
    }
}