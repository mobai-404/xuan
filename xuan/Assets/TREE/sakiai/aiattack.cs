using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TheKiwiCoder;

public class aiattack : ActionNode
{
    public Animator animator;
    // 新增：记录开始计时的时间
    private float startTime;
    // 新增：定义等待时间（1秒）
    private readonly float waitTime = 1.8f;
    public bool[] attack;
    public tanfancheck tanfancheck;
    protected override void OnStart()
    {
        tanfancheck = GameObject.Find("tanfancheck").GetComponent<tanfancheck>();
        animator = GameObject.Find("saki22").GetComponent<Animator>();
        // 启动时播放攻击动画
        animator.SetBool("walk", false);
        if (attack[0] == true)
        {
            tanfancheck.nowattack = "up";
            animator.SetTrigger("attack1");
        }
        if (attack[1] == true)
        {
            tanfancheck.nowattack = "left";
            animator.SetTrigger("attackleft");
        }
        if (attack[2] == true)
        {
            tanfancheck.nowattack = "up";
            animator.SetTrigger("attackup");
        }
        if (attack[3] == true)
        {
            tanfancheck.nowattack = "down";
            animator.SetTrigger("attackdown");
        }
        if (attack[4] == true)
        {
            tanfancheck.nowattack = "right";
            animator.SetTrigger("attackright");
        }
        // 记录当前时间，作为计时起点
        startTime = Time.time;
    }

    protected override void OnStop()
    {
    }

    protected override State OnUpdate()
    {
        // 计算已经等待的时间
        float elapsedTime = Time.time - startTime;

        // 如果等待时间不足1秒，返回Running；否则返回Success
        if (elapsedTime < waitTime)
        {
            return State.Running;
        }
        else
        {
            return State.Success;
        }
    }
}