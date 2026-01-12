using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;

public class aidistancecheck : ActionNode
{
    public LayerMask enemyLayer;
    public float detectRange = 10f;
    public Transform transform;
    public Transform player;

    public float dis1 = 3;
   public NavMeshAgent navAgent;
    public Animator animator;
    Vector3 target;
    public float arriveThreshold = 0.1f;
    protected override void OnStart() {
        transform = context.transform;
        navAgent = context.agent;
        animator = GameObject.Find("saki22").GetComponent<Animator>();

    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
           
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > detectRange)
        {
            // ¼ÆËã10Ã×Î»ÖÃ

            return State.Failure;
        }


       
        return State.Success;
    }
}
