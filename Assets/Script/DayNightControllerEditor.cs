#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DayNightController))]
public class DayNightControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DayNightController controller = (DayNightController)target;

        // 绘制默认属性
        DrawDefaultInspector();

        EditorGUILayout.Space(20);
        EditorGUILayout.LabelField("快捷控制", EditorStyles.boldLabel);

        // 快捷按钮
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("清晨 (5:00)"))
        {
            controller.SetTime(5f);
        }
        if (GUILayout.Button("正午 (12:00)"))
        {
            controller.SetTime(12f);
        }
        if (GUILayout.Button("黄昏 (18:00)"))
        {
            controller.SetTime(18f);
        }
        if (GUILayout.Button("午夜 (0:00)"))
        {
            controller.SetTime(0f);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // 时间控制
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("暂停时间"))
        {
            controller.ToggleTimePause();
        }
        if (GUILayout.Button("恢复正常流速"))
        {
            controller.SetTimeSpeed(60f);
        }
        if (GUILayout.Button("2倍速"))
        {
            controller.SetTimeSpeed(120f);
        }
        if (GUILayout.Button("10倍速"))
        {
            controller.SetTimeSpeed(600f);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        // 显示当前信息
        EditorGUILayout.LabelField("当前状态", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"游戏时间: {controller.displayTime}");
        EditorGUILayout.LabelField($"时间段: {controller.currentTimeSlot}");
        EditorGUILayout.LabelField($"过渡进度: {controller.transitionProgress:F2}");

        // 重新绘制
        if (GUI.changed)
        {
            EditorUtility.SetDirty(controller);
        }
    }
}
#endif