using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class aidumppi : ActionNode
{
    public Animator animator;
    // 新增：记录开始计时的时间
    private float startTime;
    // 新增：定义等待时间（1秒）
    private readonly float waitTime = 1f;
    public tanfancheck tanfancheck;
    protected override void OnStart()
    {
        tanfancheck = GameObject.Find("tanfancheck").GetComponent<tanfancheck>();
        animator = GameObject.Find("saki22").GetComponent<Animator>();
       enemydump enemydump = GameObject.Find("saki22").GetComponent<enemydump>();
        enemydump.dump = true;
        animator.SetBool("walk", false);
        animator.Play("dumppi", 1, 0f);
        tanfancheck.nowattack = "up";
        // 记录当前时间，作为计时起点

    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        // 计算已经等待的时间
       

        // 如果等待时间不足1秒，返回Running；否则返回Success
        
            return State.Success;
        
    }
}