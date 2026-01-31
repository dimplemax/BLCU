using UnityEngine;
using System;

/// <summary>
/// 成就数据配置类 - 独立脚本版本
/// 用于存储所有成就的配置信息（名称、类型、解锁条件）
/// </summary>
[CreateAssetMenu(fileName = "AchievementData", menuName = "营造匠师/成就数据", order = 2)]
public class AchievementDataSO : ScriptableObject
{
    /// <summary>
    /// 所有成就数据列表
    /// </summary>
    public AchievementData[] allAchievements;

    /// <summary>
    /// 单个成就的数据结构
    /// </summary>
    [Serializable]
    public class AchievementData
    {
        /// <summary>
        /// 成就名称（如“巧夺天工”“榫卯大师”）
        /// </summary>
        public string achievementName;

        /// <summary>
        /// 成就类型（对应 GameDataManager 中的枚举）
        /// </summary>
        public GameDataManager.AchievementType achievementType;

        /// <summary>
        /// 解锁所需数值（如完成5个任务、组装50个构件）
        /// </summary>
        public int requiredValue;

        /// <summary>
        /// 成就描述（可选，用于显示成就详情）
        /// </summary>
        [Tooltip("成就详细描述（可选）")]
        public string achievementDesc;
    }
}