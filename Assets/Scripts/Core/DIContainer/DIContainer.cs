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
            Validate();

            Initialize()
                .Inject();

            return true;
        }

        DIContainer Initialize()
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

            return this;
        }

        bool Validate()
        {
            foreach (var registration in registerd.Values)
            {
                foreach (var param in registration.Params)
                {
                    if (!registerd.ContainsKey(param.ParameterType))
                    {
                        Debug.LogWarning($"{param.ParameterType}을 찾지 못했습니다");

                        continue;
                    }
                }
            }

            return true;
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

        DIContainer Inject()
        {
            foreach (var registration in registerd.Values)
            {
                var type = registration.GetType();
                typeof(type) instance = (type)registration.Instance;
                object[] paramInfos = registration.Params; 

                registration.Method?.Invoke(instance, paramInfos);
            }
            return this;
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
                // if (!method.IsDefined(typeof(InjectAttribute), true))
                //     continue;
                // 해당 주석은 추후 별도의 필터링이 필요할시 사용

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