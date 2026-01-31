using UnityEngine;

/// <summary>
/// 玩家输入管理 - 统一处理PC/VR输入
/// </summary>
public class PlayerInput : MonoBehaviour
{
    private Camera mainCamera;
    private ComponentInteract currentTargetComp; // 当前瞄准的构件

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        // 射线检测瞄准构件
        RaycastHit hit;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit, BuildInteractConfig.PickupDistance))
        {
            ComponentInteract targetComp = hit.collider.GetComponent<ComponentInteract>();
            if (targetComp != null)
            {
                currentTargetComp = targetComp;
                UIManager.Instance.ShowPickupPrompt(true);
            }
            else
            {
                currentTargetComp = null;
                UIManager.Instance.ShowPickupPrompt(false);
            }
        }
        else
        {
            currentTargetComp = null;
            UIManager.Instance.ShowPickupPrompt(false);
        }

        // 拾取/放下构件
        if (Input.GetMouseButtonDown(0))
        {
            if (currentTargetComp != null && !currentTargetComp.isHolding)
            {
                currentTargetComp.PickupComponent();
            }
            else if (currentTargetComp != null && currentTargetComp.isHolding)
            {
                currentTargetComp.DropComponent();
            }
        }

        // 右键观察模式
        if (Input.GetMouseButtonDown(1) && currentTargetComp != null)
        {
            currentTargetComp.EnterObserveMode();
        }
        if (Input.GetMouseButtonUp(1) && currentTargetComp != null)
        {
            currentTargetComp.ExitObserveMode();
        }

        // 长按分解构件（按R键）
        if (Input.GetKeyDown(KeyCode.R) && currentTargetComp != null && currentTargetComp.isHolding)
        {
            currentTargetComp.DecomposeComponent();
        }
    }

    /// <summary>
    /// 获取交互输入（E键）
    /// </summary>
    public bool GetInteractInput()
    {
        return Input.GetKeyDown(KeyCode.E);
    }
}
