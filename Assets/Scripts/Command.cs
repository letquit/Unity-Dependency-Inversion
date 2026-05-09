using UnityEngine;

/// <summary>
/// 命令接口：
/// 这是所有动作的“契约”。
/// 无论是技能、普通攻击还是移动，只要实现了这个接口，就能被你的系统统一管理。
/// </summary>
public interface Command
{
    // 获取命令的名称（用于调试或UI显示）
    public string Name { get; }
    
    // 执行动作的核心方法
    public void Execute();
}

/// <summary>
/// 技能命令：
/// 具体的命令实现类。它将“技能数据”包装成了一个“可执行的动作”。
/// </summary>
public class AbilityCommand : Command
{
    // 技能名称（实现接口属性）
    public string Name { get; }
    
    // 【关键点】：持有数据引用
    // 这个类内部保存了具体的技能配置数据（AbilityData）。
    // 这样在执行时，就可以读取数据里的伤害、冷却时间等信息。
    public AbilityData Ability { get; }

    /// <summary>
    /// 构造函数：
    /// 在创建命令时，必须传入具体的技能数据。
    /// 这实现了“数据”与“行为”的绑定。
    /// </summary>
    /// <param name="ability">技能配置数据（ScriptableObject）</param>
    public AbilityCommand(AbilityData ability)
    {
        Name = ability.name; // 提取名称
        Ability = ability;   // 保存数据引用
    }

    /// <summary>
    /// 执行逻辑：
    /// 这里是技能释放的具体入口。
    /// 目前只是打印日志，实际项目中这里会调用 Ability 里的数据来扣血、播放特效等。
    /// </summary>
    public void Execute()
    {
        Debug.Log($"Using ability { Name }");
        
        // 实际逻辑示例（伪代码）：
        // if (Ability is DamageAbility damageAbility)
        // {
        //     target.TakeDamage(damageAbility.damageValue);
        // }
        // Ability.PlayEffect();
    }
}