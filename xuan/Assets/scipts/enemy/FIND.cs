using TheKiwiCoder;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(NavMeshAgent))]
public class find : MonoBehaviour
{
    public Transform player;
    public float detectRange = 10f;
    public float dis1;
    private NavMeshAgent navAgent;
    private Animator animator;
    public Rig rig;
    void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("walk"))
        {
            rig.weight = 1;
        }

        else { rig.weight = 0; }
        if (animator.GetCurrentAnimatorStateInfo(1).IsName("attack4"))
        {
            animator.SetLayerWeight(1, 1);
        }
        else
        {
            animator.SetLayerWeight(1, 0);
        }
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectRange && distance >= dis1)
        {
            // ¼ÆËã10Ã×Î»ÖÃ
            Vector3 target = player.position + (transform.position - player.position).normalized * dis1;
            navAgent.SetDestination(target);
            animator.SetBool("walk", true);

        }
        else
        {
            navAgent.ResetPath();
            animator.SetBool("walk", false);






            animator.SetTrigger("attack1");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}