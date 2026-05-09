using UnityEngine;
using DependencyInjection; // 必须引用 DI 命名空间，才能使用 [Provide] 和 IDependencyProvider

namespace DependencyInjection
{
    /// <summary>
    /// 环境系统接口：
    /// 定义了环境模块必须具备的能力。
    /// 使用接口可以让外部调用者不依赖具体实现类。
    /// </summary>
    public interface IEnvironmentSystem
    {
        // 定义提供服务的工厂方法（通常与 [Provide] 方法对应）
        EnvironmentSystem ProvideEnvironmentSystem();
        
        // 定义初始化方法
        void Initialize();
    }
    
    /// <summary>
    /// 环境系统实现：
    /// 1. 继承 MonoBehaviour：作为 Unity 组件挂载在场景中。
    /// 2. 实现 IDependencyProvider：告诉 Injector 这是一个服务提供者。
    /// 3. 实现 IEnvironmentSystem：对外暴露环境系统的功能。
    /// </summary>
    public class EnvironmentSystem : MonoBehaviour, IDependencyProvider, IEnvironmentSystem
    {
        /// <summary>
        /// 服务提供者方法：
        /// [Provide] 标签告诉 Injector 调用这个方法，并将返回值注册到容器中。
        /// 这里返回了 "this"，意味着将当前组件实例注册为服务。
        /// </summary>
        /// <returns>返回当前的 EnvironmentSystem 实例</returns>
        [Provide]
        public EnvironmentSystem ProvideEnvironmentSystem()
        {
            return this;
        }

        /// <summary>
        /// 初始化逻辑：
        /// 这里编写具体的环境初始化代码（如生成树木、设置雾效等）。
        /// </summary>
        public void Initialize()
        {
            Debug.Log("EnvironmentSystem.Initialize()");
            // 实际逻辑可能包括：
            // - 生成程序化地形
            // - 设置时间系统
            // - 初始化天气管理器
        }
    }
}