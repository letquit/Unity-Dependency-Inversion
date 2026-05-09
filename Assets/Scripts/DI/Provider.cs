using UnityEngine;
using DependencyInjection; // 引用 DI 命名空间

namespace DependencyInjection
{
    /// <summary>
    /// 通用服务提供者：
    /// 负责将纯 C# 类（非 MonoBehaviour）注册到 DI 容器中。
    /// 挂载在场景任意物体上即可生效。
    /// </summary>
    public class Provider : MonoBehaviour, IDependencyProvider
    {
        /// <summary>
        /// 注册 ServiceA
        /// 每次调用都会 new 一个新实例（瞬态服务）
        /// </summary>
        [Provide]
        public ServiceA ProvideServiceA()
        {
            return new ServiceA();
        }

        /// <summary>
        /// 注册 ServiceB
        /// 同样是瞬态服务
        /// </summary>
        [Provide]
        public ServiceB ProvideServiceB()
        {
            return new ServiceB();
        }
        
        /// <summary>
        /// 注册 FactoryA
        /// 工厂本身被注册为单例（如果 Provider 是单例）或瞬态
        /// 其他类可以注入 FactoryA 来创建 ServiceA
        /// </summary>
        [Provide]
        public FactoryA ProvideFactoryA()
        {
            return new FactoryA();
        }
    }

    /// <summary>
    /// 纯 C# 服务类 A
    /// 不包含 Unity 依赖，易于单元测试
    /// </summary>
    public class ServiceA
    {
        public void Initialize(string message = null)
        {
            Debug.Log($"ServiceA.Initialize({message})");
            // 纯业务逻辑，例如数据处理、算法计算
        }
    }
    
    /// <summary>
    /// 纯 C# 服务类 B
    /// </summary>
    public class ServiceB
    {
        public void Initialize(string message = null)
        {
            Debug.Log($"ServiceB.Initialize({message})");
        }
    }

    /// <summary>
    /// 工厂类 A：
    /// 负责创建和管理 ServiceA 的生命周期。
    /// 这里演示了简单的缓存（单例）逻辑。
    /// </summary>
    public class FactoryA
    {
        private ServiceA cachedServiceA;

        /// <summary>
        /// 获取 ServiceA 实例
        /// 如果已存在则返回缓存，否则创建新的
        /// </summary>
        public ServiceA CreateServiceA()
        {
            if (cachedServiceA == null)
            {
                cachedServiceA = new ServiceA();
            }

            return cachedServiceA;
        }
    }
}