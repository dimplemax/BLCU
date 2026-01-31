using UnityEngine;

/// <summary>
/// AI导航全局配置 - 适配宋代建筑场景的移动参数
/// </summary>
public static class AINavConfig
{
    // 不同NPC移动速度
    public const float MasterSpeed = 2.0f;      // 李师傅移动速度（较慢，符合匠师身份）
    public const float ApprenticeSpeed = 3.0f;  // 学徒小木移动速度（较快）
    public const float TouristSpeed = 2.5f;     // 游客移动速度

    // 寻路停止距离
    public const float StopDistance = 1.5f;     // 距离玩家停止的距离
    public const float AngularSpeed = 120f;     // NPC转向速度

    // 交互触发距离
    public const float InteractDistance = 3.0f; // 触发对话的距离
}
