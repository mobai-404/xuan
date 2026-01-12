using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;
using static TreeEditor.TreeEditorHelper;
using UnityEngine.UIElements;

public class findai : ActionNode
{
    public LayerMask enemyLayer;
    public float detectRange = 10f;
    public Transform  transform;
    public Transform player;
    public GameObject aiGameObject;

    public float dis1;
    private NavMeshAgent navAgent;
    private Animator animator;
  
    protected override void OnStart() {

        Debug.Log("aaaaaaaaaaaaaaa");
        transform = aiGameObject.GetComponent<Transform>();
       
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (player == null)
            {
                return State.Success;
            }
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectRange && distance >= dis1)
        {
            Debug.Log(transform.position);
            return State.Success;




        }
        return State.Success;
    }
}
