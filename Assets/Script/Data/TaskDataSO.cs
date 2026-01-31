using UnityEngine;

/// <summary>
/// 任务数据配置文件 - ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "TaskData", menuName = "营造匠师/任务数据")]
public class TaskDataSO : ScriptableObject
{
    [System.Serializable]
    public class BuildTask
    {
        public int taskId;
        public string taskName; // 任务名称（如"斗拱组装挑战"）
        public string taskDesc; // 任务描述
        public ComponentInteract.ComponentType[] requiredComponents; // 所需构件类型
        public int requiredCount; // 所需数量
        public string reward; // 任务奖励（如"解锁彩绘体验"）
        public bool isCompleted; // 是否完成
    }

    public BuildTask[] allTasks; // 所有任务列表
}
