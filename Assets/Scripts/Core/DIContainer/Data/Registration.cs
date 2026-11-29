using System.Reflection;

namespace Core.DIContainer.Data
{
    public class Registration
    {
        /// <summary>
        /// 실객체 저장
        /// </summary>
        public object Instance;
        
        /// <summary>
        /// 메서드 정보 저장
        /// </summary>
        public MethodInfo Method;
        
        /// <summary>
        /// 메서드의 파라미터 정보를 배열 형태로 저장
        /// </summary>
        public ParameterInfo[] Params;

        public MethodInfo InitializeMethod;
    }
}