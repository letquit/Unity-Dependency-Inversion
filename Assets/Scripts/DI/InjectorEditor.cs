using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
namespace DependencyInjection
{
    /// <summary>
    /// Injector 的自定义编辑器：
    /// [CustomEditor(typeof(Injector))] 告诉 Unity：
    /// “当用户在 Inspector 面板选中 Injector 组件时，用我这个类来绘制界面”。
    /// </summary>
    [CustomEditor(typeof(Injector))]
    public class InjectorEditor : Editor
    {
        /// <summary>
        /// 核心绘制方法：
        /// 每当 Inspector 窗口重绘时（比如鼠标移上去、点击按钮），这个方法就会被调用。
        /// </summary>
        public override void OnInspectorGUI()
        {
            // 1. 绘制默认面板
            // 这行代码会保留 Injector 组件原本的样子（比如显示 Script 字段等）。
            // 如果不写这行，面板上就只剩下下面两个按钮了。
            DrawDefaultInspector();

            // 2. 获取目标对象
            // target 是 UnityEditor.Editor 类的属性，代表当前在 Inspector 中被选中的对象（即 Injector 实例）。
            Injector injector = (Injector) target;

            // 3. 绘制“验证依赖”按钮
            if (GUILayout.Button("Validate Dependencies"))
            {
                // 调用 Injector 内部的逻辑，检查场景中是否缺胳膊少腿
                injector.ValidateDependencies();
            }

            // 4. 绘制“清空依赖”按钮
            if (GUILayout.Button("Clear All Injectable Fields"))
            {
                // 调用 Injector 的逻辑，把所有 [Inject] 字段强制设为 null
                injector.ClearDependencies();
                
                // 【关键点】：标记为脏（Dirty）
                // 告诉 Unity 编辑器：“这个对象被修改了，请把它标记为未保存状态，并在必要时保存场景”。
                // 如果没有这行，清空操作可能在编辑器层面不会生效，或者无法撤销。
                EditorUtility.SetDirty(injector);
            }
        }
    }
}
#endif