using UnityEngine;

public class CharacterRotation : MonoBehaviour
{
    [Header("旋转设置")]
    [Tooltip("旋转速度")]
    public float rotationSpeed = 10f;
    [Tooltip("引用主摄像头")]
    public Camera mainCamera;  // 可在Inspector中指定主摄像头

    void Start()
    {
        // 如果未指定摄像头，自动获取主摄像头
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        HandleRotationInput();
       
    }

    /// <summary>
    /// 处理旋转输入
    /// </summary>
    private void HandleRotationInput()
    {
        // 计算基于摄像头的目标方向
        Vector3 targetDirection = GetCameraBasedDirection();

        // 根据输入旋转角色（绕自身Y轴）
        if (Input.GetKey(KeyCode.W))
        {
            RotateToDirection(targetDirection); // 前（摄像头朝向）
        }
        else if (Input.GetKey(KeyCode.S))
        {
            RotateToDirection(-targetDirection); // 后（摄像头反方向）
        }
        else if (Input.GetKey(KeyCode.A))
        {
            // 左方向：摄像头朝向的左侧（垂直于摄像头前方向）
            Vector3 leftDirection = Quaternion.Euler(0, -90, 0) * targetDirection;
            RotateToDirection(leftDirection);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            // 右方向：摄像头朝向的右侧（垂直于摄像头前方向）
            Vector3 rightDirection = Quaternion.Euler(0, 90, 0) * targetDirection;
            RotateToDirection(rightDirection);
        }
    }

    /// <summary>
    /// 获取基于摄像头的水平前方向（忽略高度）
    /// </summary>
    private Vector3 GetCameraBasedDirection()
    {
        if (mainCamera == null) return Vector3.forward;

        // 获取摄像头的前方向，忽略Y轴（只保留水平方向）
        Vector3 cameraForward = mainCamera.transform.forward;
        cameraForward.y = 0; // 确保方向在水平面上
        cameraForward.Normalize(); // 归一化方向向量

        return cameraForward;
    }

    /// <summary>
    /// 绕自身Y轴平滑旋转到目标方向
    /// </summary>
    private void RotateToDirection(Vector3 targetDirection)
    {
        if (targetDirection.sqrMagnitude < 0.01f) return; // 避免无效方向

        // 计算目标旋转角度（只绕Y轴）
        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);

        // 平滑旋转（绕自身Y轴）
        this.transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}