using UnityEngine;
using System.Collections.Generic;

public class suo : MonoBehaviour
{
    // 检测范围
    public float detectRange = 20f;
    // 最小锁定距离（过近时自动取消锁定）
    public float minLockDistance = 1f; // 可在Inspector中调整
    // 玩家摄像机
    public Camera playerCam;
    // 敌人标签（默认Enemy）
    public string enemyTag = "Enemy";
    // 旋转平滑度
    public float rotationSpeed = 5f;
    // 锁定时的偏移（避免摄像头完全对准敌人中心）
    public Vector3 lockOffset = new Vector3(0, 1f, 0);

    // 当前锁定的敌人
    private Transform currentLockedEnemy;
    // 原始父对象（用于恢复摄像头归属）
    private Transform originalCamParent;
    // 存储锁定前的旋转（用于解除锁定时恢复）
    private Quaternion originalCamRotation;
    public ThirdPersonCamera ThirdPersonCamera;
    public move move;
    void Start()
    {
        // 记录摄像头原始父对象和旋转
        if (playerCam != null)
        {
            originalCamParent = playerCam.transform.parent;
            originalCamRotation = playerCam.transform.rotation;
        }
        else
        {
            Debug.LogError("请指定玩家摄像机");
        }
    }

    void Update()
    {
      
        if (Input.GetMouseButtonDown(2))
        {
            // 已锁定则解除
            if (currentLockedEnemy != null)
            {
                UnlockTarget();
            }
            // 未锁定则寻找目标（找到后才执行锁定逻辑）
            else
            {
                // 只有找到有效目标时才会赋值currentLockedEnemy
                FindAndLockEnemy();

            }
        }

        // 如果有锁定目标（确保不为null才执行后续逻辑）
        if (currentLockedEnemy != null)
        {
            // 检查摄像头与敌人的距离是否过近
            CheckDistanceAndUnlock();

            // 保持摄像头对准（只有距离正常且目标不为null时才执行）
            if (currentLockedEnemy != null)
            {
                LockCameraOnTarget();
            }
        }
    }

    // 查找并锁定最靠近屏幕中心的敌人（没有有效目标时不执行任何锁定操作）
    void FindAndLockEnemy()
    {
        // 摄像机未赋值直接返回
        if (playerCam == null)
        {
            Debug.LogWarning("摄像机未指定，无法查找目标");
            return;
        }

        // 查找所有Enemy标签的敌人
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        if (enemies.Length == 0)
        {
            Debug.Log("没有找到Enemy标签的敌人");
            return;
        }

        List<GameObject> validEnemies = new List<GameObject>();

        // 筛选条件：在检测范围内 + 在视野中 + 距离摄像头不小于最小锁定距离
        foreach (var enemy in enemies)
        {
            // 跳过已销毁的敌人
            if (enemy == null) continue;

            // 距离玩家的检测范围检查
            float distanceToPlayer = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToPlayer > detectRange) continue;

            // 距离摄像头的最小距离检查（避免近距离锁定）
            float distanceToCam = Vector3.Distance(playerCam.transform.position, enemy.transform.position);
            if (distanceToCam < minLockDistance) continue;

            // 视野检查（转换为视口坐标，确保在屏幕内且在摄像机前方）
            Vector3 viewPos = playerCam.WorldToViewportPoint(enemy.transform.position);
            if (viewPos.z > 0 && viewPos.x > 0 && viewPos.x < 1 && viewPos.y > 0 && viewPos.y < 1)
            {
                validEnemies.Add(enemy);
            }
        }

        // 没有有效敌人时直接返回，不执行任何锁定逻辑
        if (validEnemies.Count == 0)
        {
            Debug.Log("没有找到符合条件的敌人（不在视野内/距离过近/超出检测范围）");
            return;
        }

        // 找到最靠近屏幕中心的敌人
        Transform closestEnemy = null;
        float minDistance = float.MaxValue;
        Vector2 screenCenter = new Vector2(0.5f, 0.5f);

        foreach (var enemy in validEnemies)
        {
            if (enemy == null) continue;

            Vector3 viewPos = playerCam.WorldToViewportPoint(enemy.transform.position);
            Vector2 enemyScreenPos = new Vector2(viewPos.x, viewPos.y);
            float distanceToCenter = Vector2.Distance(enemyScreenPos, screenCenter);

            if (distanceToCenter < minDistance)
            {
                minDistance = distanceToCenter;
                closestEnemy = enemy.transform;
            }
        }

        // 只有找到有效目标时才赋值并执行锁定逻辑
        if (closestEnemy != null)
        {
            currentLockedEnemy = closestEnemy;
            // 记录锁定时的原始旋转
            originalCamRotation = playerCam.transform.rotation;
            Debug.Log($"锁定敌人: {currentLockedEnemy.name}, 距离摄像头: {Vector3.Distance(playerCam.transform.position, currentLockedEnemy.position):F2}m");
            move.enemy = currentLockedEnemy;
            move.suo = true;
        }
        else
        {
            Debug.Log("未找到可锁定的敌人");
        }
    }

    // 锁定摄像头到目标（只旋转，不改变位置）- 确保目标不为null才执行
    void LockCameraOnTarget()
    {
        if (playerCam == null || currentLockedEnemy == null) return;

        // 计算目标位置（添加偏移）
        Vector3 targetPosition = currentLockedEnemy.position + lockOffset;
        // 计算看向目标的旋转角度（基于当前摄像头位置）
        Quaternion targetRotation = Quaternion.LookRotation(targetPosition - playerCam.transform.position);
        // 只平滑旋转摄像头（不改变位置）
        playerCam.transform.rotation = Quaternion.Lerp(playerCam.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        // 确保ThirdPersonCamera不为null再赋值
        if (ThirdPersonCamera != null)
        {
            ThirdPersonCamera.enemy = currentLockedEnemy;
        }
    }

    // 检查摄像头与敌人的距离，过近则取消锁定
    void CheckDistanceAndUnlock()
    {
        if (playerCam == null || currentLockedEnemy == null) return;

        // 计算摄像头到敌人的实际距离
        float distanceToCam = Vector3.Distance(playerCam.transform.position, currentLockedEnemy.position);

        // 如果距离小于最小锁定距离，取消锁定
        if (distanceToCam < minLockDistance)
        {
            Debug.Log($"距离过近（{distanceToCam:F2}m < {minLockDistance}m），取消锁定 {currentLockedEnemy.name}");
            UnlockTarget();
        }
    }

    // 解除锁定（恢复原始旋转）
  public  void UnlockTarget()
    {
        currentLockedEnemy = null;
        // 恢复摄像头原始旋转
        if (playerCam != null)
        {
            playerCam.transform.rotation = originalCamRotation;
        }
        // 重置ThirdPersonCamera的enemy引用（确保不为null）
        if (ThirdPersonCamera != null)
        {
            ThirdPersonCamera.enemy = null;
        }
        Debug.Log("已解除锁定");
        ThirdPersonCamera.t1 = true;
        move.suo = false;
    }

    // 调试显示锁定状态和距离信息
    void OnGUI()
    {
        if (currentLockedEnemy != null)
        {
            float distanceToCam = Vector3.Distance(playerCam.transform.position, currentLockedEnemy.position);
            GUI.Label(new Rect(Screen.width / 2 - 80, Screen.height / 2 - 15, 160, 30),
                $"锁定中: {currentLockedEnemy.name} (距离: {distanceToCam:F2}m)");
        }
        else
        {
            GUI.Label(new Rect(Screen.width / 2 - 30, Screen.height / 2 - 15, 60, 30), "未锁定");
        }

        // 显示最小锁定距离提示
        GUI.Label(new Rect(10, Screen.height - 30, 200, 30), $"最小锁定距离: {minLockDistance}m");
    }

    // 绘制检测范围和最小距离范围
    void OnDrawGizmosSelected()
    {
        // 摄像机未赋值时不绘制gizmo
        if (playerCam == null) return;

        // 绘制最大检测范围（红色）
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);

        // 绘制最小锁定距离范围（黄色）
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(playerCam.transform.position, minLockDistance);

        // 绘制锁定线（绿色）- 只有锁定目标存在时才绘制
        if (currentLockedEnemy != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(playerCam.transform.position, currentLockedEnemy.position + lockOffset);
        }
    }
}