using UnityEngine;

public class CameraController : MonoBehaviour
{
    // 单例模式
    public static CameraController Instance;

    private Transform observeTarget; // 观察模式的目标构件
    private bool isInObserveMode = false; // 是否处于观察模式
    private Vector3 originalCameraPos; // 进入观察模式前的相机初始位置
    private Quaternion originalCameraRot; // 进入观察模式前的相机初始旋转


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
    }


    // 设置观察模式的目标构件
    public void SetObserveTarget(Transform target)
    {
        observeTarget = target;
    }


    // 进入/退出观察模式
    public void EnterObserveMode(bool isEnter)
    {
        isInObserveMode = isEnter;

        if (isEnter)
        {
            // 记录相机初始状态
            originalCameraPos = Camera.main.transform.position;
            originalCameraRot = Camera.main.transform.rotation;

            // 让相机移动到目标构件附近（可根据需求调整距离）
            Camera.main.transform.position = observeTarget.position + Vector3.back * 2f;
            Camera.main.transform.LookAt(observeTarget);
        }
        else
        {
            // 退出观察模式，恢复相机初始状态
            Camera.main.transform.position = originalCameraPos;
            Camera.main.transform.rotation = originalCameraRot;
            observeTarget = null;
        }
    }


    private void Update()
    {
        // 观察模式下，支持鼠标控制相机旋转/缩放（可根据需求调整）
        if (isInObserveMode && observeTarget != null)
        {
            // 鼠标右键拖动旋转
            if (Input.GetMouseButton(1))
            {
                float x = Input.GetAxis("Mouse X") * 2f;
                float y = Input.GetAxis("Mouse Y") * 2f;
                Camera.main.transform.RotateAround(observeTarget.position, Vector3.up, x);
                Camera.main.transform.RotateAround(observeTarget.position, Camera.main.transform.right, -y);
            }

            // 鼠标滚轮缩放
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            Camera.main.transform.Translate(Vector3.forward * scroll * 5f);
        }
    }
}
