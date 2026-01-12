using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lookatp : MonoBehaviour
{
    public bool look;
    public Transform player;
    // 转向速度（控制平滑程度）
    public float turnSmoothness = 6f;

    void Update()
    {
        if (look == true)
        {
            if (player == null) return;


            Vector3 targetDir = player.position - transform.position;
            targetDir.y = 0; // 固定Y轴，只在水平面上旋转


            if (targetDir.magnitude > 0.1f) // 避免位置重叠时出错
            {
                Quaternion targetRot = Quaternion.LookRotation(targetDir);

                transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, turnSmoothness * Time.deltaTime);
            }
        }
    }
}
