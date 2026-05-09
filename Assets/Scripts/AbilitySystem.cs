using System.Collections.Generic;
using UnityEngine;
using UnityUtils; // 引用工具库，用于 IsNullOrEmpty 扩展方法

/// <summary>
/// 技能系统接口：
/// 定义了技能管理器的“契约”。
/// 高层模块（Hero）只看这个接口，完全不知道具体的 AbilitySystem 实现细节。
/// </summary>
public interface IAbilitySystem
{
    // 获取当前的命令列表（通常用于UI显示或调试）
    List<Command> Commands { get; }
    
    // 增删改查的基本操作
    void Add(Command command);
    void Remove(Command command);
    void Swap(Command commandA, Command commandB);
    
    // 执行指定索引的技能
    void ExecuteCommandAt(int index);
    
    // 调试方法
    void Debug();
}

/// <summary>
/// 技能系统实现类：
/// 这是一个纯粹的逻辑管理器。它维护了一个命令列表，并提供操作方法。
/// </summary>
public class AbilitySystem : IAbilitySystem
{
    // --- 数据核心 ---
    // 技能本质上就是一个命令列表。
    // 这里使用只读属性，防止外部直接替换整个列表，保证数据安全。
    public List<Command> Commands { get; } = new List<Command>();
    
    // --- 建造者模式核心 ---
    
    // 【关键点】：私有构造函数
    // 强制外部必须通过 Builder 来创建实例。
    // 这保证了 AbilitySystem 一旦被创建，就是初始化完成的（里面肯定有命令）。
    private AbilitySystem() { }

    /// <summary>
    /// 内部静态建造者类：
    /// 负责将“数据（AbilityData）”转化为“行为（Command）”并组装进系统。
    /// </summary>
    public class Builder
    {
        private IEntity entity;          // 技能的所有者（如 Hero）
        List<AbilityData> abilities;     // 技能的数据配置列表

        // 1. 传入所有者
        public Builder(IEntity entity)
        {
            this.entity = entity;
        }
        
        // 2. 传入数据（支持链式调用）
        public Builder WithAbilities(List<AbilityData> abilities)
        {
            this.abilities = abilities;
            return this;
        }

        /// <summary>
        /// 3. 构建最终产品
        /// 这是“工厂”逻辑的具体落地：
        /// 遍历数据 -> 创建命令 -> 组装进系统
        /// </summary>
        public IAbilitySystem Build()
        {
            // 创建空的系统实例
            var abilitySystem = new AbilitySystem();
            
            // 核心转化逻辑：
            // 把静态的 AbilityData 包装成动态的 AbilityCommand
            foreach (var ability in abilities)
            {
                abilitySystem.Add(new AbilityCommand(ability));
            }
            
            return abilitySystem; // 返回配置好的系统
        }
    }
    
    // --- 接口实现 ---

    public void Add(Command command)
    {
        Commands.Add(command);
    }
    
    public void Remove(Command command)
    {
        Commands.Remove(command);
    }
    
    /// <summary>
    /// 交换技能位置：
    /// 常用于 UI 拖拽排序（比如把大招从位置 3 换到位置 1）。
    /// 这里复用了 UnityUtils 的扩展方法，代码非常简洁。
    /// </summary>
    public void Swap(Command commandA, Command commandB)
    {
        // 找到两个命令在列表中的索引，然后交换
        // 注意：如果列表中有重复命令，IndexOf 会返回第一个匹配项
        Commands.Swap(Commands.IndexOf(commandA), Commands.IndexOf(commandB));
    }
    
    /// <summary>
    /// 执行技能：
    /// 根据索引（比如按键 1, 2, 3）触发对应的命令。
    /// </summary>
    public void ExecuteCommandAt(int index)
    {
        Commands[index].Execute();
    }
    
    /// <summary>
    /// 调试打印：
    /// 验证系统里到底装了哪些技能。
    /// </summary>
    public void Debug()
    {
        if (Commands.IsNullOrEmpty())
        {
            UnityEngine.Debug.Log("Command is null or empty");
            return;
        }
        
        foreach (var command in Commands)
        {
            UnityEngine.Debug.Log(command.Name);
        }
    }
}