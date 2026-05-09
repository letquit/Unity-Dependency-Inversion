using System;
using System.Collections.Generic;
using DependencyInjection; // 引用你的DI框架
using Malevolent;          // 引用之前的单例库（虽然这里不再继承它了）
using UnityEngine;
using UnityServiceLocator;

/// <summary>
/// 技能系统工厂：
/// 这是一个 MonoBehaviour，同时也是一个依赖提供者。
/// 它的作用不是自己管理全局状态，而是作为“制造商”，为场景中的角色生产技能系统。
/// </summary>
public class AbilitySystemFactory : MonoBehaviour, IDependencyProvider
{
    // ==========================================
    // 【旧时代的遗迹】：单例模式
    // ==========================================
    // public class AbilitySystemFactory : Singleton<AbilitySystemFactory>
    // 以前你可能通过 AbilitySystemFactory.Instance 来访问它。
    // 缺点：全局只有一个实例，难以管理不同角色的独立状态，且耦合度高。

    // ==========================================
    // 【新时代的架构】：依赖注入
    // ==========================================

    // 旧的服务定位器写法（已废弃）：
    // private void Awake() { ServiceLocator.ForSceneOf(this).Register(this); }
    // 现在不需要了，因为 Injector 会自动扫描 IDependencyProvider。

    /// <summary>
    /// 核心方法：自我提供
    /// [Provide] 标签告诉 Injector：“请把这个方法的返回值（也就是我自己）注册到容器里”。
    /// 这样，Hero 类就可以通过 [Inject] 自动获取到这个工厂了。
    /// </summary>
    [Provide]
    public AbilitySystemFactory ProvideAbilitySystemFactory()
    {
        return this;
    }

    // 旧的无参创建方法（已废弃）：
    // public IAbilitySystem CreateAbilitySystem() { return new AbilitySystem(); }
    // 缺点：创建出来的系统是空的，或者只能使用全局默认配置。

    /// <summary>
    /// 核心方法：创建技能系统
    /// 这是一个标准的工厂方法。
    /// 它接收“上下文数据”（entity 和 abilities），然后利用 Builder 模式组装出成品。
    /// </summary>
    /// <param name="entity">技能系统的所有者（比如 Hero 或 Enemy）</param>
    /// <param name="abilities">该角色拥有的技能数据列表</param>
    /// <returns>配置好的 IAbilitySystem 实例</returns>
    public IAbilitySystem CreateAbilitySystem(IEntity entity, List<AbilityData> abilities)
    {
        // 链式调用 Builder：
        // 1. new Builder(entity)：绑定所有者
        // 2. .WithAbilities(abilities)：注入数据
        // 3. .Build()：生成最终对象
        return new AbilitySystem.Builder(entity).WithAbilities(abilities).Build();
    }
}