using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection; // 核心：用于反射，读取特性和字段
using Malevolent;        // 引用之前的 Singleton 基类
using UnityEngine;

namespace DependencyInjection
{
    // --- 特性定义（标签） ---

    /// <summary>
    /// 注入标记：
    /// 打在字段或方法上，表示“我需要这个类型的实例，请自动塞给我”。
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method)]
    public sealed class InjectAttribute : PropertyAttribute { }

    /// <summary>
    /// 提供标记：
    /// 打在方法上，表示“这个方法返回一个实例，请把它注册到容器里，供别人使用”。
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ProvideAttribute : PropertyAttribute { }

    // --- 接口定义 ---

    /// <summary>
    /// 依赖提供者接口：
    /// 这是一个“标记接口”，不需要实现任何方法。
    /// 只要一个 MonoBehaviour 实现了这个接口，Injector 就会去扫描它身上的 [Provide] 方法。
    /// </summary>
    public interface IDependencyProvider { }

    /// <summary>
    /// 依赖注入核心容器：
    /// 继承自 Singleton，确保全局只有一个注入器。
    /// 执行顺序设为 -1000，确保在所有其他脚本 Awake 之前完成注入。
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class Injector : Singleton<Injector>
    {
        // 反射标志位：查找所有公有和私有的实例成员
        private const BindingFlags k_bindingFlags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        
        // 核心注册表：Key是类型（如 typeof(AudioManager)），Value是具体的实例对象
        private readonly Dictionary<Type, object> registry = new Dictionary<Type, object>();

        protected override void Awake()
        {
            base.Awake();

            // 1. 查找所有场景中的物体，筛选出实现了 IDependencyProvider 的组件
            var providers = FindMonoBehaviours().OfType<IDependencyProvider>();

            // 2. 注册阶段：先收集所有“供货商”
            foreach (var provider in providers)
            {
                RegisterProvider(provider);
            }
            
            // 3. 注入阶段：收集所有“消费者”，并给它们赋值
            var injectables = FindMonoBehaviours().Where(IsInjectable);
            foreach (var injectable in injectables)
            {
                Inject(injectable);
            }
        }
        
        /// <summary>
        /// 执行注入：
        /// 扫描目标对象身上的 [Inject] 字段和方法，并从注册表中查找实例赋值。
        /// </summary>
        private void Inject(object instance)
        {
            var type = instance.GetType();
            
            // --- 字段注入逻辑 ---
            var injectableFields = type.GetFields(k_bindingFlags)
                .Where(member => Attribute.IsDefined(member, typeof(InjectAttribute)));

            foreach (var injectableField in injectableFields)
            {
                if (injectableField.GetValue(instance) != null)
                {
                    Debug.LogWarning($"[Injector] Field '{injectableField.Name}' of class '{type.Name}' is already set.");
                }
                
                var fieldType = injectableField.FieldType;
                var resolvedInstance = Resolve(fieldType); // 从字典里找
                
                if (resolvedInstance == null)
                {
                    throw new Exception($"注入失败：找不到 {fieldType.Name} 的实例，无法注入到 {type.Name}");
                }

                injectableField.SetValue(instance, resolvedInstance); // 暴力赋值（即使是私有字段）
                Debug.Log($"字段注入成功：{ fieldType.Name } -> { type.Name }");
            }

            // --- 方法注入逻辑 ---
            var injectableMethods = type.GetMethods(k_bindingFlags)
                .Where(member => Attribute.IsDefined(member, typeof(InjectAttribute)));

            foreach (var injectableMethod in injectableMethods)
            {
                // 获取方法需要的参数类型列表
                var requiredParameters = injectableMethod.GetParameters().Select(parameter => parameter.ParameterType)
                    .ToArray();
                
                // 根据参数类型，从注册表中解析出对应的实例列表
                var resolveInstances = requiredParameters.Select(Resolve).ToArray();
                
                if (resolveInstances.Any(resolvedInstance => resolvedInstance == null))
                {
                    throw new Exception($"方法注入失败：{type.Name}.{injectableMethod.Name} 缺少依赖");
                }

                // 调用该方法，并传入解析好的实例
                injectableMethod.Invoke(instance, resolveInstances);
                Debug.Log($"方法注入成功：{ type.Name }.{injectableMethod.Name}");
            }
        }

        // ==========================================
        // 编辑器辅助工具（Validate & Clear）
        // ==========================================

        /// <summary>
        /// 验证依赖：
        /// 在编辑器模式下运行，检查场景中是否缺胳膊少腿，无需运行游戏。
        /// </summary>
        public void ValidateDependencies()
        {
            var monoBehaviours = FindMonoBehaviours();
            var providers = monoBehaviours.OfType<IDependencyProvider>();
            // 收集所有 Provider 能提供的类型
            var provideDependencies = GetProvideDependencies(providers);

            // 查找所有需要注入但找不到提供者的字段
            var invalidDependencies = monoBehaviours
                .SelectMany(mb => mb.GetType().GetFields(k_bindingFlags), (mb, field) => new { mb, field })
                .Where(t => Attribute.IsDefined(t.field, typeof(InjectAttribute))) // 只要打了 [Inject]
                .Where(t => !provideDependencies.Contains(t.field.FieldType) && t.field.GetValue(t.mb) == null) // 且类型不在提供列表中
                .Select(t => $"[Validation] {t.mb.GetType()} is missing dependency {t.field.FieldType.Name} on GameObject {t.mb.gameObject.name}");

            var invalidDependencyList = invalidDependencies.ToList();

            if (!invalidDependencyList.Any())
            {
                Debug.Log("[Validation] All dependencies are valid.");
            }
            else
            {
                Debug.LogError($"[Validation] {invalidDependencyList.Count} dependencies are invalid:");
                foreach (var invalidDependency in invalidDependencyList)
                {
                    Debug.LogError(invalidDependency);
                }
            }
        }
        
        // 辅助：获取所有 Provider 提供的类型集合
        private HashSet<Type> GetProvideDependencies(IEnumerable<IDependencyProvider> providers)
        {
            var provideDependencies = new HashSet<Type>();
            foreach (var provider in providers)
            {
                var methods = provider.GetType().GetMethods(k_bindingFlags);
                foreach (var method in methods)
                {
                    if (!Attribute.IsDefined(method, typeof(ProvideAttribute))) continue;
                    var returnType = method.ReturnType;
                    provideDependencies.Add(returnType);
                }
            }
            return provideDependencies;
        }

        /// <summary>
        /// 清空依赖：
        /// 把所有 [Inject] 字段设为 null，用于重置环境或调试。
        /// </summary>
        public void ClearDependencies()
        {
            foreach (var monoBehaviour in FindMonoBehaviours())
            {
                var type = monoBehaviour.GetType();
                var injectableFields = type.GetFields(k_bindingFlags)
                    .Where(member => Attribute.IsDefined(member, typeof(InjectAttribute)));

                foreach (var injectableField in injectableFields)
                {
                    injectableField.SetValue(monoBehaviour, null);
                }
            }
            Debug.Log("[Injector] All injectable fields cleared.");
        }

        /// <summary>
        /// 解析服务：
        /// 根据类型从注册表中获取实例。
        /// </summary>
        private object Resolve(Type type)
        {
            registry.TryGetValue(type, out var resolvedInstance);
            return resolvedInstance;
        }

        /// <summary>
        /// 检查对象是否包含需要注入的成员：
        /// 通过反射检查类身上是否有 [Inject] 标记的字段或方法。
        /// </summary>
        private static bool IsInjectable(MonoBehaviour obj)
        {
            var members = obj.GetType().GetMembers(k_bindingFlags);
            return members.Any(member => Attribute.IsDefined(member, typeof(InjectAttribute)));
        }

        /// <summary>
        /// 注册提供者：
        /// 扫描 Provider 身上的 [Provide] 方法，执行它们，并将返回值存入注册表。
        /// </summary>
        private void RegisterProvider(IDependencyProvider provider)
        {
            var methods = provider.GetType().GetMethods(k_bindingFlags);

            foreach (var method in methods)
            {
                // 只处理打了 [Provide] 标签的方法
                if (!Attribute.IsDefined(method, typeof(ProvideAttribute))) continue;
                
                var returnType = method.ReturnType;
                // 动态调用该方法，获取实例
                var provideInstance = method.Invoke(provider, null);
                
                if (provideInstance != null)
                {
                    registry.Add(returnType, provideInstance);
                    Debug.Log($"注册服务：{ returnType.Name } (来自 { provider.GetType().Name })");
                }
                else
                {
                    throw new Exception($"提供者 {provider.GetType().Name} 返回了空实例");
                }
            }
        }

        // 辅助方法：查找场景中所有 MonoBehaviour
        private static MonoBehaviour[] FindMonoBehaviours()
        {
            return FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.InstanceID);
        }
    }
}