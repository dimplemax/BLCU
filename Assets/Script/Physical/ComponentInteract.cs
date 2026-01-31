using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 建筑构件交互控制 - 拖拽、旋转、吸附、分解
/// </summary>
public class ComponentInteract : MonoBehaviour
{
    public enum ComponentType { SunMao, Dougong, Liang, Zhu, Wa } // 榫卯、斗拱、梁、柱、瓦
    [Header("构件信息")]
    public ComponentType componentType;
    public string componentName; // 构件名称（如"燕尾榫"）
    public string componentDesc; // 构件描述（建筑知识）

    [Header("交互设置")]
    public bool isPickable = true; // 是否可拾取
    public bool isSnappable = true; // 是否可吸附
    public Transform snapTarget; // 吸附目标位置

    [Header("视觉反馈")]
    public Material highlightMat; // 高亮材质
    public Material normalMat; // 普通材质
    public GameObject highlightEffect; // 吸附成功特效

    private MeshRenderer meshRenderer;
    private Rigidbody rb;
    // 【核心修改】改为public，允许外部脚本访问
    public bool isHolding = false; // 是否被玩家持有
    public bool isSnapped = false; // 是否已吸附
    private Transform playerCamera; // 玩家相机（第一人称）
    private List<ComponentInteract> childComponents = new List<ComponentInteract>(); // 子构件（用于分解）

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // 默认无物理效果
        playerCamera = Camera.main.transform;

        // 获取子构件
        foreach (Transform child in transform)
        {
            ComponentInteract childComp = child.GetComponent<ComponentInteract>();
            if (childComp != null)
            {
                childComponents.Add(childComp);
            }
        }
    }

    private void Update()
    {
        if (isHolding)
        {
            // 跟随鼠标/手柄移动
            FollowPlayer();
            // 旋转控制
            RotateComponent();
            // 检测吸附
            if (isSnappable && snapTarget != null)
            {
                CheckSnap();
            }
        }
    }

    /// <summary>
    /// 玩家拾取构件
    /// </summary>
    public void PickupComponent()
    {
        if (!isPickable || isSnapped) return;
        isHolding = true;
        rb.isKinematic = true;
        // 高亮显示
        meshRenderer.material = highlightMat;
        highlightEffect.SetActive(true);
    }

    /// <summary>
    /// 玩家放下构件
    /// </summary>
    public void DropComponent()
    {
        if (!isHolding) return;
        isHolding = false;
        if (!isSnapped)
        {
            rb.isKinematic = false;
            rb.AddForce(Vector3.down * 0.5f, ForceMode.Impulse);
        }
        // 恢复普通材质
        meshRenderer.material = normalMat;
        highlightEffect.SetActive(false);
    }

    /// <summary>
    /// 构件跟随玩家移动
    /// </summary>
    private void FollowPlayer()
    {
        // 计算目标位置（玩家前方固定距离）
        Vector3 targetPos = playerCamera.position + playerCamera.forward * BuildInteractConfig.PickupDistance;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 10f);
    }

    /// <summary>
    /// 旋转构件（鼠标滚轮/VR扳机）
    /// </summary>
    private void RotateComponent()
    {
        // PC端：鼠标滚轮控制旋转
        float rotateX = Input.GetAxis("Mouse ScrollWheel") * BuildInteractConfig.RotateSpeed;
        transform.Rotate(Vector3.right, rotateX, Space.World);

        // VR端：手柄扳机控制（需对接VR输入系统）
        // float vrRotate = VRInput.Instance.TriggerAxis * BuildInteractConfig.RotateSpeed;
        // transform.Rotate(Vector3.up, vrRotate, Space.World);
    }

    /// <summary>
    /// 检测吸附条件
    /// </summary>
    private void CheckSnap()
    {
        float distance = Vector3.Distance(transform.position, snapTarget.position);
        if (distance <= BuildInteractConfig.SnapDistance)
        {
            // 自动吸附到目标位置
            transform.position = snapTarget.position;
            transform.rotation = snapTarget.rotation;
            isSnapped = true;
            // 通知任务系统更新进度
            TaskManager.Instance.UpdateComponentProgress(componentType);
            // 播放吸附成功音效
            AudioManager.Instance.PlaySound("SnapSuccess");
        }
    }

    /// <summary>
    /// 层次分解（长按触发）
    /// </summary>
    public void DecomposeComponent()
    {
        foreach (var childComp in childComponents)
        {
            childComp.transform.parent = null;
            childComp.DropComponent();
        }
        childComponents.Clear();
    }

    /// <summary>
    /// 进入观察模式（右键点击）
    /// </summary>
    public void EnterObserveMode()
    {
        CameraController.Instance.SetObserveTarget(transform);
        CameraController.Instance.EnterObserveMode(true);
        // 显示构件描述
        UIManager.Instance.ShowComponentDesc(componentName, componentDesc);
    }

    /// <summary>
    /// 退出观察模式
    /// </summary>
    public void ExitObserveMode()
    {
        CameraController.Instance.EnterObserveMode(false);
        UIManager.Instance.HideComponentDesc();
    }
}
