using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animtrigger : MonoBehaviour
{
 public move move;
    public MeshCollider MeshCollider;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnAttackEnd()
    {

        move.isAttacking = false; // 攻击结束，恢复移动能力
    }
    public void trstart()
    {
        MeshCollider.enabled = true;

    }
}
