using Unity.VisualScripting;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("目标对象")]
    [Tooltip("需要跟随的角色")]
    public Transform target;

    [Header("自由视角设置")]
    [Tooltip("相机与目标的距离")]
    public float distance = 5.0f;
    [Tooltip("相机高度偏移")]
    public float height = 2.0f;
    [Tooltip("鼠标灵敏度")]
    public float sensitivity = 10.0f;

    [Header("视角限制")]
    [Tooltip("最大上仰角度")]
    public float maxYAngle = 60.0f;
    [Tooltip("最大下俯角度")]
    public float minYAngle = -30.0f;

    [Header("锁定视角设置")]
    [Tooltip("锁定时的水平旋转偏移（度）")]
    public float lockHorizontalOffset = 0f;
    [Tooltip("锁定时的垂直旋转偏移（度）")]
    public float lockVerticalOffset = 10f;
    [Tooltip("与目标的高度差（正数在上方）")]
    public float height1 = 1f;
    [Tooltip("平滑移动速度（值越大越灵敏）")]
    public float smoothSpeed = 6f;
    [Tooltip("左右偏移")]
    public float rightOffset = 0f;
    [Tooltip("摄像头与主角距离")]
    public float cameraDistance = 5f;

    private float currentX = 0.0f;
    private float currentY = 0.0f;
    public CharacterController characterController;
    public bool t1 = true;
    Vector3 vector31;
    public Transform enemy;

    [Tooltip("与目标的前后距离（正数在后方）")]
    public float distance1 = 5f;

    private Vector3 _worldOffset;
    public string gedang;
    public bool tanfan;
    public bool jia;
    public bool jian;
    public int speed1;
    public int speed2;
    float a;
    void Start()
    {
        // 如果未指定目标，则默认跟随自身
        if (target != null)
        {
            // 初始化世界偏移：基于目标初始朝向计算
            // 即使目标旋转，这个偏移量也保持不变
            _worldOffset =
                -target.forward * distance1   // 前后方向（初始后方为正）
                + target.right * rightOffset      // 左右方向（初始右侧为正）
                + Vector3.up * height1;      // 高度方向
        }

        // 隐藏鼠标光标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(2))
        {
            t1 = !t1;
        }
        if (tanfan) // 简化tanfan == true
        {
            jia=true;
            tanfan = false;
           a = Time.time;
        }
            if (jia)
            {
                speed1 = 500;
                speed2 = 10000;
                // 方向判断简化为switch
                switch (gedang)
                {
                    case "up": cmove(1f, 0f); break;
                    case "down": cmove(-1f, 0f); break;
                    case "left": cmove(0f, 1f); break;
                    case "right": cmove(0f, -1f); break;
                }
            int i = 60;
                if (lockHorizontalOffset >= i || lockHorizontalOffset <= -i || height1 >= 1.5 || height1 <= 0)
                {
                jia = false;
                if (lockHorizontalOffset >= i)
                {
                    lockHorizontalOffset = i;
                }
                if (lockHorizontalOffset <= -i)
                {
                    lockHorizontalOffset = -i;
                }
                if (height1 >= 1.5)
                {
                    height1 = 1.5f;
                }
                if (height1 <= 0)
                {
                    height1 = 0;
                }
            }
            }
        if (Time.time - a >= 0.5 && Time.time - a <= 1)
        {
            lockHorizontalOffset = 0f; height1 = 1f;


        }

        /* if (jian)
         {
             speed1 = 5;
             speed2 = 2;
             switch (gedang)
             {
                 case "up": cmove(-1f, 0f); break;
                 case "down": cmove(1f, 0f); break;
                 case "left": cmove(0f, -1f); break;
                 case "right": cmove(0f, 1f); break;
             }
             // 修复1：&&替代||，都达标才复位
             if ((lockHorizontalOffset >= -0.1 || lockHorizontalOffset <= 0.1) && (height1 >= 0.9 || height1 <= 1.1))
             {
                 lockHorizontalOffset = 0f; height1 = 1f;
             }
             // 修复2：范围判断替代==
             if (Mathf.Abs(lockHorizontalOffset) <= 0.01f && Mathf.Abs(height1 - 1f) <= 0.01f)
             {
                 jia = true; jian = false; tanfan = false;
             }
         }*/






    }
    void cmove(float x, float y)
    {
        lockHorizontalOffset+=y*speed1*Time.deltaTime;

        height1 += x*speed2*Time.deltaTime;


    }
    void LateUpdate()
    {
        if (t1 == true)
        {
            if (target == null) return;

            // 获取鼠标输入
            currentX += Input.GetAxis("Mouse X") * sensitivity;
            currentY += Input.GetAxis("Mouse Y") * sensitivity;

            // 限制上下视角角度
            currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);

            // 计算相机位置
            Quaternion rotation = Quaternion.Euler(-currentY, currentX, 0);

            Vector3 direction = new Vector3(0, 0, -distance);
            Vector3 desiredPosition = target.position + new Vector3(0, height, 0) + rotation * direction;

            // 设置相机位置和旋转
            transform.position = desiredPosition;

            transform.LookAt(target.position + new Vector3(0, height * 0.5f, 0));
        }
        else
        {
            // 确保主角和敌人都存在
            if (target == null || enemy == null) return;

            // 计算主角到敌人的方向向量
            Vector3 enemyDirection = (enemy.position - target.position).normalized;

            // 添加旋转偏移
            Quaternion rotationOffset = Quaternion.Euler(lockVerticalOffset, lockHorizontalOffset, 0);
            Vector3 offsetDirection = rotationOffset * enemyDirection;

            // 计算摄像头目标位置
            Vector3 targetPosition = target.position - offsetDirection * cameraDistance;
            targetPosition.y += height1;

            // 平滑移动到目标位置
            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                smoothSpeed * Time.deltaTime
            );

            // 让摄像头看向主角（带旋转偏移）
            Vector3 enemyLookPos = enemy.position + Vector3.up * (lockVerticalOffset * 0.1f);
            transform.LookAt(enemyLookPos);
        }
    }

}