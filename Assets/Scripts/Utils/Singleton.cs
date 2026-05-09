using System;
using UnityEngine;

namespace Malevolent
{
    /// <summary>
    /// 通用单例基类：
    /// 继承自 MonoBehaviour，利用泛型实现“一次编写，到处复用”的单例模式。
    /// T : Component 约束确保传入的必须是 Unity 组件（如 MonoBehaviour 或 Camera 等）。
    /// </summary>
    public class Singleton<T> : MonoBehaviour where T : Component
    {
        // --- 核心静态变量 ---
        
        // 存储全局唯一的实例引用
        protected static T instance;

        // --- 静态访问属性 ---

        /// <summary>
        /// 快速检查实例是否存在（避免空引用异常）。
        /// 例如：if (MyManager.HasInstance) { ... }
        /// </summary>
        public static bool HasInstance => instance != null;

        /// <summary>
        /// 安全获取实例：如果存在则返回，不存在则返回 null。
        /// 不会触发自动创建逻辑，适合用于“检查但不打扰”的场景。
        /// </summary>
        public static T TryGetInstance() => HasInstance ? instance : null;

        /// <summary>
        /// 直接获取当前实例的快捷方式（等同于 Instance，但只读）。
        /// </summary>
        public static T Current => instance;

        /// <summary>
        /// 核心单例访问器：
        /// 懒加载（Lazy Loading）逻辑——第一次访问时才去查找或创建。
        /// </summary>
        public static T Instance
        {
            get
            {
                // 1. 如果内存中已经有实例，直接返回（性能最优）
                if (instance == null)
                {
                    // 2. 尝试在场景中查找是否已经存在该类型的组件
                    // 注意：Unity 2023.1+ 使用 FindFirstObjectByType，旧版本通常用 FindObjectOfType
                    instance = FindFirstObjectByType<T>();
                    
                    // 3. 如果场景里没有，说明是第一次调用，自动创建一个！
                    if (instance == null)
                    {
                        GameObject obj = new GameObject();
                        obj.name = typeof(T).Name + "AutoCreated"; // 命名规范，方便调试
                        instance = obj.AddComponent<T>();
                    }
                }

                return instance;
            }
        }

        // --- 生命周期方法 ---

        // 利用 Awake 自动注册自己为单例
        protected virtual void Awake() => InitializeSingleton();

        /// <summary>
        /// 初始化逻辑：
        /// 确保在运行时（Play Mode）将当前对象注册为全局静态实例。
        /// </summary>
        protected virtual void InitializeSingleton()
        {
            // 如果不在运行模式（比如在编辑器模式下），不进行注册，防止污染静态数据
            if (!Application.isPlaying)
            {
                return;
            }
            
            // 将“当前这个脚本（this）”赋值给静态变量 instance
            // 这样后续调用 Instance 属性时，就会直接返回这个已经存在的对象
            instance = this as T;
        }
    }
}