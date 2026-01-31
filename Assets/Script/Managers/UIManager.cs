using UnityEngine;
using TMPro;

/// <summary>
/// UI管理核心类 - 统一控制所有游戏UI的显示/隐藏
/// 适配PlayerInput、ComponentInteract、TaskManager等脚本的UI调用
/// </summary>
public class UIManager : MonoBehaviour
{
    // 单例模式 - 保证全局唯一访问
    public static UIManager Instance;

    #region UI引用（需在Unity编辑器中拖入对应组件）
    [Header("拾取提示UI")]
    public GameObject pickupPromptPanel; // 拾取构件的提示面板（显示“按左键拾取”）
    public TextMeshProUGUI pickupPromptText; // 拾取提示文本

    [Header("构件描述UI")]
    public GameObject componentDescPanel; // 构件详情面板（观察模式显示）
    public TextMeshProUGUI componentNameText; // 构件名称文本
    public TextMeshProUGUI componentDescText; // 构件描述文本

    [Header("任务完成UI")]
    public GameObject taskCompletePanel; // 任务完成提示面板
    public TextMeshProUGUI taskCompleteTitle; // 任务完成标题
    public TextMeshProUGUI taskCompleteReward; // 任务奖励文本

    [Header("成就解锁UI")]
    public GameObject achievementUnlockPanel; // 成就解锁提示面板
    public TextMeshProUGUI achievementNameText; // 成就名称文本

    [Header("交互提示UI（NPC）")]
    public GameObject npcInteractPrompt; // NPC交互提示（显示“按E交互”）
    #endregion

    #region 初始化
    private void Awake()
    {
        // 单例模式初始化
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景保留
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 初始隐藏所有UI面板
        HideAllUI();
    }

    /// <summary>
    /// 初始隐藏所有UI面板
    /// </summary>
    private void HideAllUI()
    {
        pickupPromptPanel.SetActive(false);
        componentDescPanel.SetActive(false);
        taskCompletePanel.SetActive(false);
        achievementUnlockPanel.SetActive(false);
        npcInteractPrompt.SetActive(false);
    }
    #endregion

    #region 拾取提示相关（适配PlayerInput调用）
    /// <summary>
    /// 显示/隐藏拾取提示
    /// </summary>
    /// <param name="isShow">是否显示</param>
    public void ShowPickupPrompt(bool isShow)
    {
        pickupPromptPanel.SetActive(isShow);
        if (isShow)
        {
            pickupPromptText.text = "按左键拾取构件"; // 可根据需求修改文本
        }
    }
    #endregion

    #region 构件描述相关（适配ComponentInteract调用）
    /// <summary>
    /// 显示构件名称和描述（观察模式）
    /// </summary>
    /// <param name="name">构件名称</param>
    /// <param name="desc">构件描述</param>
    public void ShowComponentDesc(string name, string desc)
    {
        componentDescPanel.SetActive(true);
        componentNameText.text = name;
        componentDescText.text = desc;
    }

    /// <summary>
    /// 隐藏构件描述面板
    /// </summary>
    public void HideComponentDesc()
    {
        componentDescPanel.SetActive(false);
    }
    #endregion

    #region 任务完成相关（适配TaskManager调用）
    /// <summary>
    /// 显示任务完成提示
    /// </summary>
    /// <param name="taskName">任务名称</param>
    /// <param name="reward">任务奖励</param>
    public void ShowTaskCompleteUI(string taskName, string reward)
    {
        taskCompletePanel.SetActive(true);
        taskCompleteTitle.text = $"任务完成：{taskName}";
        taskCompleteReward.text = $"奖励：{reward}";

        // 3秒后自动隐藏任务完成面板
        Invoke(nameof(HideTaskCompleteUI), 3f);
    }

    /// <summary>
    /// 隐藏任务完成面板
    /// </summary>
    private void HideTaskCompleteUI()
    {
        taskCompletePanel.SetActive(false);
    }
    #endregion

    #region 成就解锁相关（适配GameDataManager调用）
    /// <summary>
    /// 显示成就解锁提示
    /// </summary>
    /// <param name="achievementName">成就名称</param>
    public void ShowAchievementUnlock(string achievementName)
    {
        achievementUnlockPanel.SetActive(true);
        achievementNameText.text = $"成就解锁：{achievementName}";

        // 2秒后自动隐藏成就面板
        Invoke(nameof(HideAchievementUnlock), 2f);
    }

    /// <summary>
    /// 隐藏成就解锁面板
    /// </summary>
    private void HideAchievementUnlock()
    {
        achievementUnlockPanel.SetActive(false);
    }
    #endregion

    #region NPC交互提示（适配NPCDialogue调用）
    /// <summary>
    /// 显示/隐藏NPC交互提示
    /// </summary>
    /// <param name="isShow">是否显示</param>
    public void ShowNPCInteractPrompt(bool isShow)
    {
        npcInteractPrompt.SetActive(isShow);
        if (isShow)
        {
            // 可在面板中添加文本组件，这里示例设置提示文本
            TextMeshProUGUI npcPromptText = npcInteractPrompt.GetComponentInChildren<TextMeshProUGUI>();
            if (npcPromptText != null)
            {
                npcPromptText.text = "按E与NPC交互";
            }
        }
    }
    #endregion
}
