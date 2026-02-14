using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class aianim: ActionNode
{
    public Animator animator;
    public bool run ;
    public bool walk;
    public bool nomalwalk;
    public bool jumpback;
    public bool dianbu;
    protected override void OnStart() {
        animator = GameObject.Find("saki22").GetComponent<Animator>();
        if (run==true)
        {
           
            animator.SetBool("run", true);
           
        }
        else
        {
            animator.SetBool("run", false);
        
        }
        if (jumpback == true)
        {
         
            animator.SetTrigger("jumpback");

        }
        else
        {
            animator.SetBool("jumpback", false);

        }
        if (walk == true)
        {

            animator.SetBool("walk", true);

        }
        else
        {
            animator.SetBool("walk", false);

        }
        if (dianbu == true)
        {

            animator.SetBool("dianbu", true);

        }
        else
        {
            animator.SetBool("dianbu", false);

        }
        if (nomalwalk == true)
        {
            
            animator.SetBool("nomalwalk", true);

        }
        else
        {
            animator.SetBool("nomalwalk", false);

        }
        if (nomalwalk == true)
        {

            animator.SetBool("nomalwalk", true);

        }
        else
        {
            animator.SetBool("nomalwalk", false);

        }
    }

    protected override void OnStop() {
    }

    protected override State OnUpdate() {
       
        return State.Success;
    }
}
