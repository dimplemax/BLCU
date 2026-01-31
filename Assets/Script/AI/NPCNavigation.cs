using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// NPC导航控制 - 实现寻路、跟随、交互触发
/// </summary>
public class NPCNavigation : MonoBehaviour
{
    public enum NPCType { Master, Apprentice, Tourist, Merchant }
    [Header("NPC类型")]
    public NPCType npcType;

    [Header("目标对象")]
    public Transform targetPlayer; // 跟随的玩家对象

    private NavMeshAgent navAgent;
    private NPCDialogue npcDialogue; // 对话系统引用
    private float currentSpeed;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        npcDialogue = GetComponent<NPCDialogue>();
        SetNPCSpeed();
    }

    private void Update()
    {
        if (targetPlayer == null) return;

        // 设置寻路目标
        navAgent.SetDestination(targetPlayer.position);

        // 检测交互距离
        float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
        if (distanceToPlayer <= AINavConfig.InteractDistance)
        {
            navAgent.isStopped = true;
            // 朝向玩家
            transform.LookAt(new Vector3(targetPlayer.position.x, transform.position.y, targetPlayer.position.z));
            // 触发对话提示
            npcDialogue.ShowInteractPrompt();
        }
        else
        {
            navAgent.isStopped = false;
            npcDialogue.HideInteractPrompt();
        }
    }

    /// <summary>
    /// 根据NPC类型设置移动速度
    /// </summary>
    private void SetNPCSpeed()
    {
        switch (npcType)
        {
            case NPCType.Master:
                currentSpeed = AINavConfig.MasterSpeed;
                break;
            case NPCType.Apprentice:
                currentSpeed = AINavConfig.ApprenticeSpeed;
                break;
            case NPCType.Tourist:
                currentSpeed = AINavConfig.TouristSpeed;
                break;
            case NPCType.Merchant:
                currentSpeed = 0; // 商贩固定位置
                navAgent.isStopped = true;
                break;
        }
        navAgent.speed = currentSpeed;
        navAgent.stoppingDistance = AINavConfig.StopDistance;
        navAgent.angularSpeed = AINavConfig.AngularSpeed;
    }

    /// <summary>
    /// 强制NPC移动到指定位置（用于任务引导）
    /// </summary>
    public void MoveToPosition(Vector3 targetPos)
    {
        if (npcType == NPCType.Merchant) return;
        navAgent.SetDestination(targetPos);
        navAgent.isStopped = false;
    }
}
