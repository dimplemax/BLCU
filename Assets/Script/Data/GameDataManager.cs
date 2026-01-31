using UnityEngine;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

/// <summary>
/// 游戏数据管理 - 存档、读档、任务进度、成就管理
/// </summary>
public class GameDataManager : MonoBehaviour
{
   

    public static GameDataManager Instance; // 单例

    [Header("数据配置")]
    public TaskDataSO taskData; // 任务数据配置
    public AchievementDataSO achievementData; // 成就数据配置

    private PlayerData saveData; // 玩家存档数据
    private string savePath; // 存档路径

    private void Awake()
    {
        // 单例模式（增加空引用防护）
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return; // 避免后续代码执行
        }

        // 设置存档路径
        savePath = Application.persistentDataPath + "/buildmaster.save";
        LoadGameData();
    }

    /// <summary>
    /// 成就类型枚举（补充缺失的定义）
    /// </summary>
    public enum AchievementType
    {
        TaskComplete,    // 完成任务数量
        ComponentCount,  // 组装构件数量
        ScrollCollect    // 收集卷轴数量
    }

    /// <summary>
    /// 玩家数据类 - 序列化存储
    /// </summary>
    [Serializable]
    public class PlayerData
    {
        public int currentTaskId; // 当前任务ID
        public bool[] taskCompletion; // 任务完成状态
        public bool[] achievementUnlock; // 成就解锁状态
        public int scrollCount; // 卷轴收集数量
        public float buildAccuracy; // 建造精度
        public int totalComponentCount; // 新增：已组装构件总数（对接TaskManager）
    }

    /// <summary>
    /// 初始化玩家数据（增加全量空值防护）
    /// </summary>
    private void InitPlayerData()
    {
        saveData = new PlayerData();
        saveData.currentTaskId = 0;
        saveData.scrollCount = 0;
        saveData.buildAccuracy = 0f;
        saveData.totalComponentCount = 0; // 初始化构件总数

        // 任务数据空防护
        if (taskData != null && taskData.allTasks != null)
        {
            saveData.taskCompletion = new bool[taskData.allTasks.Length];
        }
        else
        {
            saveData.taskCompletion = new bool[0]; // 空数组避免报错
            Debug.LogWarning("TaskDataSO未赋值或无任务数据，任务完成状态初始化为空");
        }

        // 成就数据空防护
        if (achievementData != null && achievementData.allAchievements != null)
        {
            saveData.achievementUnlock = new bool[achievementData.allAchievements.Length];
        }
        else
        {
            saveData.achievementUnlock = new bool[0]; // 空数组避免报错
            Debug.LogWarning("AchievementDataSO未赋值或无成就数据，成就解锁状态初始化为空");
        }
    }

    /// <summary>
    /// 保存游戏数据（增加异常捕获）
    /// </summary>
    public void SaveGameData()
    {
        // 防护：存档数据为空时不保存
        if (saveData == null)
        {
            Debug.LogError("玩家存档数据为空，无法保存");
            return;
        }

        try
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = new FileStream(savePath, FileMode.Create))
            {
                formatter.Serialize(stream, saveData);
            }
            Debug.Log("游戏数据已保存：" + savePath);
        }
        catch (Exception e)
        {
            Debug.LogError("存档保存失败：" + e.Message);
        }
    }

    /// <summary>
    /// 加载游戏数据（增加异常捕获和容错）
    /// </summary>
    public void LoadGameData()
    {
        if (File.Exists(savePath))
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (FileStream stream = new FileStream(savePath, FileMode.Open))
                {
                    saveData = formatter.Deserialize(stream) as PlayerData;
                }
                Debug.Log("游戏数据已加载");

                // 兼容旧存档：补充新增的totalComponentCount字段
                if (saveData.totalComponentCount == 0 && TaskManager.Instance != null)
                {
                    saveData.totalComponentCount = TaskManager.Instance.TotalComponentCount;
                }
            }
            catch (Exception e)
            {
                Debug.LogError("存档加载失败，创建新存档：" + e.Message);
                InitPlayerData();
                SaveGameData();
            }
        }
        else
        {
            // 首次进入游戏，初始化数据
            InitPlayerData();
            SaveGameData();
            Debug.Log("首次进入游戏，创建新存档");
        }
    }

    /// <summary>
    /// 更新任务完成状态
    /// </summary>
    public void UpdateTaskCompletion(int taskId, bool isCompleted)
    {
        // 多层防护：避免数组越界
        if (saveData == null || saveData.taskCompletion == null) return;
        if (taskId < 0 || taskId >= saveData.taskCompletion.Length)
        {
            Debug.LogWarning($"任务ID {taskId} 超出范围，任务总数：{saveData.taskCompletion.Length}");
            return;
        }

        saveData.taskCompletion[taskId] = isCompleted;
        saveData.currentTaskId = taskId + 1;
        SaveGameData();

        // 检测成就解锁
        CheckAchievementUnlock();
    }

    /// <summary>
    /// 更新当前任务ID（对接TaskManager的任务切换）
    /// </summary>
    public void UpdateCurrentTaskId(int newTaskId)
    {
        if (saveData == null) return;
        saveData.currentTaskId = newTaskId;
        SaveGameData();
    }

    /// <summary>
    /// 更新建造精度
    /// </summary>
    public void UpdateBuildAccuracy(float accuracy)
    {
        if (saveData == null) return;
        saveData.buildAccuracy = accuracy;
        SaveGameData();
    }

    /// <summary>
    /// 增加卷轴收集数量
    /// </summary>
    public void AddScrollCount()
    {
        if (saveData == null) return;
        saveData.scrollCount++;
        SaveGameData();
        CheckAchievementUnlock(); // 收集卷轴后检测成就
    }

    /// <summary>
    /// 检测成就解锁条件（增加全量空值防护）
    /// </summary>
    private void CheckAchievementUnlock()
    {
        // 防护：成就数据为空时跳过
        if (achievementData == null || achievementData.allAchievements == null || saveData == null)
        {
            Debug.LogWarning("成就数据未初始化，跳过成就检测");
            return;
        }

        // 遍历所有成就，检测解锁条件
        for (int i = 0; i < achievementData.allAchievements.Length; i++)
        {
            // 已解锁则跳过
            if (i >= saveData.achievementUnlock.Length || saveData.achievementUnlock[i]) continue;

            var achievement = achievementData.allAchievements[i];
            bool isUnlocked = false;

            // 按成就类型检测条件
            switch (achievement.achievementType)
            {
                case AchievementType.TaskComplete:
                    isUnlocked = saveData.currentTaskId >= achievement.requiredValue;
                    break;
                case AchievementType.ComponentCount:
                    // TaskManager空防护
                    if (TaskManager.Instance != null)
                    {
                        isUnlocked = TaskManager.Instance.TotalComponentCount >= achievement.requiredValue;
                    }
                    break;
                case AchievementType.ScrollCollect:
                    isUnlocked = saveData.scrollCount >= achievement.requiredValue;
                    break;
            }

            // 满足条件则解锁成就
            if (isUnlocked)
            {
                UnlockAchievement(i);
            }
        }
    }

    /// <summary>
    /// 解锁成就（增加空值防护）
    /// </summary>
    private void UnlockAchievement(int achievementId)
    {
        if (saveData == null || achievementData == null || achievementData.allAchievements == null) return;
        if (achievementId < 0 || achievementId >= saveData.achievementUnlock.Length) return;

        saveData.achievementUnlock[achievementId] = true;
        // UIManager空防护
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowAchievementUnlock(achievementData.allAchievements[achievementId].achievementName);
        }
        SaveGameData();
        Debug.Log("成就解锁：" + achievementData.allAchievements[achievementId].achievementName);
    }

    /// <summary>
    /// 获取玩家当前数据（增加空值防护）
    /// </summary>
    public PlayerData GetPlayerData()
    {
        if (saveData == null)
        {
            InitPlayerData(); // 数据为空时重新初始化
        }
        return saveData;
    }
}

// /// <summary>
// /// 成就数据配置类（补充缺失的AchievementDataSO定义）
// /// </summary>
// [Serializable]
// public class AchievementDataSO : ScriptableObject
// {
//     public AchievementData[] allAchievements; // 所有成就数据

//     [Serializable]
//     public class AchievementData
//     {
//         public string achievementName; // 成就名称
//         public GameDataManager.AchievementType achievementType; // 成就类型
//         public int requiredValue; // 解锁所需数值（如完成5个任务）
//     }
// }
