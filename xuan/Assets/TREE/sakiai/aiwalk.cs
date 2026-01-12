using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class aiwalk : ActionNode
{
    public LayerMask enemyLayer;
    public float detectRange = 10f;
    public Transform transform;
    public Transform player;
    public bool walk;
    public float dis1 = 3;
   public NavMeshAgent navAgent;
    public Animator animator;
    public lookatp lookatp;
    Vector3 target;
    public float arriveThreshold = 0.1f;
    public Vector3 startpo;
    public float navspeed;
    protected override void OnStart() {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        }
        transform = context.transform;
        navAgent = context.agent;
        animator = GameObject.Find("saki22").GetComponent<Animator>();
        lookatp = GameObject.Find("saki22").GetComponent<lookatp>();
        target = player.position + (transform.position - player.position).normalized * dis1;
        startpo = player.transform.position;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate()
    {
        float distance = Vector3.Distance(transform.position, player.position);

     
        if (distance > detectRange)
        {
            lookatp.look = false;
            animator.SetBool("walk", false); // 新增：停止走路动画
            return State.Failure;
        }

        // 2. 在检测范围内 → 执行移动
        lookatp.look = true;
       navAgent.speed = navspeed;
        target = player.position + (transform.position - player.position).normalized * dis1;
        navAgent.SetDestination(target);

        // 3. 判断是否到达目标点（移到这里，能被执行）
        float distanceToTarget = Vector3.Distance(transform.position, target);
        if (distanceToTarget <= 0.3f)
        {
            animator.SetBool("walk", false); // 到达后停止走路
            return State.Success;
        }
        else
        {
            if (walk)
            {
                animator.SetBool("walk", true); // 未到达则走路
            }
            return State.Running; // 未到达，持续运行
        }
    }
}
