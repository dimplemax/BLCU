using UnityEngine;

/// <summary>
/// 任务管理 - 控制任务流程和进度更新
/// </summary>
public class TaskManager : MonoBehaviour
{
    public static TaskManager Instance;

    [Header("任务数据")]
    public TaskDataSO taskData;

    public int CurrentTaskId { get; private set; } // 当前任务ID
    public int TotalComponentCount { get; private set; } // 已组装构件总数

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // 从存档加载当前任务
        CurrentTaskId = GameDataManager.Instance.GetPlayerData().currentTaskId;
    }

    /// <summary>
    /// 更新构件组装进度
    /// </summary>
    public void UpdateComponentProgress(ComponentInteract.ComponentType compType)
    {
        TotalComponentCount++;

        // 检测当前任务是否完成
        var currentTask = taskData.allTasks[CurrentTaskId];
        int requiredCount = 0;
        foreach (var type in currentTask.requiredComponents)
        {
            if (type == compType)
            {
                requiredCount++;
            }
        }

        if (requiredCount >= currentTask.requiredCount)
        {
            // 任务完成
            CompleteCurrentTask();
        }

        // 更新建造精度（简单计算：构件位置误差率）
        float accuracy = CalculateBuildAccuracy();
        GameDataManager.Instance.UpdateBuildAccuracy(accuracy);
    }

    /// <summary>
    /// 完成当前任务
    /// </summary>
    private void CompleteCurrentTask()
    {
        GameDataManager.Instance.UpdateTaskCompletion(CurrentTaskId, true);
        CurrentTaskId = GameDataManager.Instance.GetPlayerData().currentTaskId;

        // 显示任务完成UI
        UIManager.Instance.ShowTaskCompleteUI(taskData.allTasks[CurrentTaskId - 1].taskName, taskData.allTasks[CurrentTaskId - 1].reward);

        // 播放任务完成音效
        AudioManager.Instance.PlaySound("TaskComplete");
    }

    /// <summary>
    /// 计算建造精度
    /// </summary>
    private float CalculateBuildAccuracy()
    {
        // 遍历所有已吸附构件，计算位置误差
        ComponentInteract[] allComps = FindObjectsOfType<ComponentInteract>();
        float totalAccuracy = 0f;
        int compCount = 0;

        foreach (var comp in allComps)
        {
            if (comp.isSnapped)
            {
                float distance = Vector3.Distance(comp.transform.position, comp.snapTarget.position);
                // 误差越小，精度越高（0-100）
                float accuracy = Mathf.Clamp01(1 - distance / BuildInteractConfig.SnapDistance) * 100;
                totalAccuracy += accuracy;
                compCount++;
            }
        }

        return compCount == 0 ? 0 : totalAccuracy / compCount;
    }
}
