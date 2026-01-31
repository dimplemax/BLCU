using UnityEngine;
using TMPro;

/// <summary>
/// NPC对话系统 - 匹配任务引导和知识讲解
/// </summary>
public class NPCDialogue : MonoBehaviour
{
    [Header("UI引用")]
    public GameObject interactPrompt; // 按E交互提示
    public TextMeshProUGUI dialogueText; // 对话文本
    public GameObject dialoguePanel; // 对话面板

    [Header("对话内容")]
    public string[] taskDialogues; // 任务相关对话
    public string[] knowledgeDialogues; // 建筑知识对话

    private PlayerInput playerInput; // 玩家输入引用

    private void Awake()
    {
        playerInput = FindObjectOfType<PlayerInput>();
        HideInteractPrompt();
        HideDialogue();
    }

    /// <summary>
    /// 显示交互提示
    /// </summary>
    public void ShowInteractPrompt()
    {
        interactPrompt.SetActive(true);
        // 检测玩家输入
        if (playerInput.GetInteractInput())
        {
            ShowDialogue();
        }
    }

    /// <summary>
    /// 隐藏交互提示
    /// </summary>
    public void HideInteractPrompt()
    {
        interactPrompt.SetActive(false);
    }

    /// <summary>
    /// 显示对话面板
    /// </summary>
    public void ShowDialogue()
    {
        dialoguePanel.SetActive(true);
        // 根据当前任务阶段选择对话
        int taskId = TaskManager.Instance.CurrentTaskId;
        if (taskId >= 0 && taskId < taskDialogues.Length)
        {
            dialogueText.text = taskDialogues[taskId];
        }
        else
        {
            // 随机显示知识对话
            int randomIdx = Random.Range(0, knowledgeDialogues.Length);
            dialogueText.text = knowledgeDialogues[randomIdx];
        }
    }

    /// <summary>
    /// 隐藏对话面板
    /// </summary>
    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}
