using UnityEngine;

namespace UnityServiceLocator 
{
    /// <summary>
    /// 启动引导器基类：
    /// 这是一个抽象类，不能直接挂载，必须继承它来写具体的引导逻辑。
    /// 它的作用是管理 ServiceLocator 的初始化时机。
    /// </summary>
    
    // [DisallowMultipleComponent]: 防止在同一个物体上挂载多个 Bootstrapper，避免重复初始化
    [DisallowMultipleComponent]
    // [RequireComponent]: 强制要求该物体必须有一个 ServiceLocator 组件。
    // 如果没加，Unity 会自动帮你加上。这保证了容器一定存在。
    [RequireComponent(typeof(ServiceLocator))]
    public abstract class Bootstrapper : MonoBehaviour 
    {
        // 缓存 ServiceLocator 组件的引用，避免频繁调用 GetComponent
        ServiceLocator container;
        
        /// <summary>
        /// 内部属性：获取容器实例
        /// 逻辑解析：
        /// 1. container.OrNull()：检查是否已经缓存了引用且该引用不为空（防止物体被销毁导致的空引用异常）。
        /// 2. ?? (空合并运算符)：如果上面是 null，则执行右边。
        /// 3. (container = GetComponent<ServiceLocator>())：从当前物体获取组件并赋值给缓存变量。
        /// 
        /// 这是一个非常高效的“懒加载”写法，既安全又节省性能。
        /// </summary>
        internal ServiceLocator Container => container.OrNull() ?? (container = GetComponent<ServiceLocator>());
        
        // 状态标志位：防止重复初始化
        bool hasBeenBootstrapped;

        /// <summary>
        /// Unity 生命周期：Awake
        /// 当场景加载或物体创建时自动调用。
        /// 这里直接调用“按需引导”方法，确保服务在最早时刻被注册。
        /// </summary>
        void Awake() => BootstrapOnDemand();
        
        /// <summary>
        /// 公开方法：按需引导
        /// 允许外部（如其他脚本或编辑器工具）手动触发初始化。
        /// </summary>
        public void BootstrapOnDemand() 
        {
            // 【双重检查/防抖逻辑】
            // 如果已经初始化过了，直接返回。
            // 这防止了因场景重载或多次调用导致的重复注册问题。
            if (hasBeenBootstrapped) return;
            
            hasBeenBootstrapped = true;
            
            // 调用抽象方法，执行子类具体的注册逻辑
            Bootstrap();
        }
        
        /// <summary>
        /// 抽象方法：引导
        /// 这是“模板方法模式”的核心。
        /// 基类只负责控制流程（Awake -> 检查 -> Bootstrap），
        /// 而具体的“注册哪些服务”、“如何配置容器”，由继承它的子类（如 GameBootstrapper）去实现。
        /// </summary>
        protected abstract void Bootstrap();
    }
}