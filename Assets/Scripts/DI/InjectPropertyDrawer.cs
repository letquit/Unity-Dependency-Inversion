#if UNITY_EDITOR
// 必须引用 UnityEditor 命名空间，因为这是编辑器专用代码
using UnityEditor; 
using UnityEngine;

namespace DependencyInjection
{
    /// <summary>
    /// 注入属性绘制器：
    /// 这是一个编辑器扩展类，专门负责绘制 [Inject] 特性标记的字段。
    /// [CustomPropertyDrawer(typeof(InjectAttribute))]：
    /// 告诉 Unity：“以后在面板上画 InjectAttribute 时，别用默认的画法，用我这个类来画”。
    /// </summary>
    [CustomPropertyDrawer(typeof(InjectAttribute))]
    public class InjectPropertyDrawer : PropertyDrawer
    {
        // 缓存图标资源，避免每帧都去加载，提升编辑器性能
        private Texture2D icon;

        /// <summary>
        /// 加载图标资源
        /// 使用 AssetDatabase 从指定路径加载图片。
        /// </summary>
        private Texture2D LoadIcon()
        {
            if (icon == null)
            {
                // 注意：这里硬编码了路径，实际项目中可能需要更灵活的处理
                icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/icon.png");
            }
            return icon;
        }

        /// <summary>
        /// 核心绘制方法：
        /// Unity 会在绘制 Inspector 面板时自动调用这个方法。
        /// position: 该字段在面板上占用的矩形区域。
        /// property: 该字段的序列化数据（包含值、类型等信息）。
        /// label: 字段的标签（即变量名）。
        /// </summary>
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // 1. 获取图标
            icon = LoadIcon();
            
            // 2. 定义图标的绘制区域（左侧 20x20 像素）
            var iconRect = new Rect(position.x, position.y, 20, 20);
            
            // 3. 调整原有字段的区域
            // 把原有区域向左缩进 24 像素，给图标腾出位置，防止文字遮挡图标
            position.xMin += 24;

            if (icon != null)
            {
                var savedColor = GUI.color; // 保存当前GUI颜色，绘制完后要还原

                // 【核心逻辑】：根据注入状态改变颜色
                // 如果 objectReferenceValue 为 null，说明注入失败（或尚未注入），保持原色。
                // 如果不为 null，说明注入成功，将图标染成绿色。
                GUI.color = property.objectReferenceValue == null ? savedColor : Color.green;
                
                // 绘制图标
                GUI.DrawTexture(iconRect, icon);
                
                GUI.color = savedColor; // 还原颜色，避免影响后续绘制
            }

            // 4. 绘制原有的字段
            // 使用调整后的 position，这样字段就会显示在图标的右侧
            EditorGUI.PropertyField(position, property, label);
        }
    }
}

#endif