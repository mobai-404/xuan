using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

public class enemyanimrig : MonoBehaviour
{
    private NavMeshAgent navAgent;
    private Animator animator;
    public Rig rig;
    void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("walk"))
        {
            rig.weight = 1;
        }

        else { rig.weight = 0; }
        if (!animator.GetCurrentAnimatorStateInfo(1).IsName("idle"))
        {
            animator.SetLayerWeight(1, 1);
        }
        else
        {
            animator.SetLayerWeight(1, 0);
        }
    }
}
