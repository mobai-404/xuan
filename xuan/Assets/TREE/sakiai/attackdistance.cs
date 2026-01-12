using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using Unity.VisualScripting;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

public class attackdistance : DecoratorNode
{
    public LayerMask enemyLayer;
    public float detectRange = 10f;
    public Transform transform;
    public Transform player;

    public float dis1 = 3;
    private NavMeshAgent navAgent;
    private Animator animator;

    protected override void OnStart() {
        transform = context.transform;
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
        
            float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= dis1)
        {


                return State.Success;


            }
        return State.Failure;
    }
}
