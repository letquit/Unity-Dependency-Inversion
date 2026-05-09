using System;
using System.Collections.Generic;
using DependencyInjection;
using UnityEngine;
using UnityServiceLocator;

/// <summary>
/// Hero 类：高层模块（业务逻辑）
/// 
/// 【依赖倒置的体现】：
/// 1. 它不再依赖具体的 AbilitySystem 类（低层细节）。
/// 2. 它依赖的是 IAbilitySystem（抽象接口）。
/// 3. 它依赖的是 AbilitySystemFactory（抽象工厂，用于解耦创建过程）。
/// </summary>
public class Hero : MonoBehaviour, IEntity
{
    // 技能数据配置（这是数据，不属于依赖倒置的核心讨论范围，但在架构中属于配置层）
    public List<AbilityData> abilities;

    // 【关键点 1：面向接口编程】
    // 这里声明的是接口 IAbilitySystem，而不是具体的 AbilitySystem 类。
    // 这意味着 Hero 根本不在乎技能系统内部是怎么写的，只要符合接口标准就行。
    [SerializeField] private IAbilitySystem abilitySystem;

    // 【关键点 2：依赖注入实现倒置】
    // [Inject] 告诉容器：“我不负责创建工厂，请外部把工厂塞给我”。
    // 这就是“倒置”：控制权从 Hero 内部转移到了外部容器。
    [Inject, SerializeField]
    private AbilitySystemFactory abilitySystemFactory;
    
    private void Start()
    {
        // ==========================================
        // 下面这些注释展示了“违反依赖倒置”的历史演进：
        // ==========================================

        // 【违反 DIP：依赖具体实现】
        // 如果取消注释，Hero 就死死绑定了 AbilitySystem 这个类。
        // 一旦 AbilitySystem 改名或逻辑大变，Hero 必须跟着改。
        // abilitySystem = new AbilitySystem();
        // abilitySystem = new ImprovedAbilitySystem();
        
        // 【违反 DIP：依赖静态单例】
        // 虽然解耦了 new，但引入了全局强耦合。
        // abilitySystem = AbilitySystemFactory.Instance.CreateAbilitySystem();

        // 【部分倒置：依赖服务定位器】
        // 还是需要在代码里主动去“找”依赖，不够纯粹。
        // abilitySystem = ServiceLocator.ForSceneOf(this).Get<AbilitySystemFactory>().CreateAbilitySystem();

        // ==========================================
        // 【符合 DIP：最终方案】
        // ==========================================
        
        // 1. 使用注入进来的工厂（依赖抽象/工厂）
        // 2. 传入 this（自己）和 abilities（数据）
        // 3. 工厂负责处理复杂的创建逻辑（低层细节），Hero 只管用结果
        abilitySystem = abilitySystemFactory.CreateAbilitySystem(this, abilities);
        
        // 验证系统构建成功
        abilitySystem.Debug();
    }

    /// <summary>
    /// 这是一个额外的“后门”，进一步体现了灵活性。
    /// 即使是运行时，外部也可以强行注入一个不同的技能系统（比如测试用的 Mock 系统）。
    /// </summary>
    public void SetAbilitySystem(IAbilitySystem abilitySystem)
    {
        this.abilitySystem = abilitySystem;
    }
}