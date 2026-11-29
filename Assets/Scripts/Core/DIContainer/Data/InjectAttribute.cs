using System;

namespace Core.DIContainer.Data
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public sealed class InjectAttribute : Attribute
    {
    }
}