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
    private  float waitTime = 1f;
    public bool[] attack;
    public tanfancheck tanfancheck;
    int num;
    protected override void OnStart()
    {
        
        tanfancheck = GameObject.Find("tanfancheck").GetComponent<tanfancheck>();
        animator = GameObject.Find("saki22").GetComponent<Animator>();
        // 启动时播放攻击动画
        animator.SetBool("walk", false);
        if (attack[0] == true)
        {

            tanfancheck.nowattack = "up";
            // animator.SetTrigger("attack1");
            animator.Play("attack4",1, 0f);
            waitTime = GetSpecifiedAnimationClipLength("attack4");
        }
        if (attack[1] == true)
        {
            tanfancheck.nowattack = "left";
            //animator.SetTrigger("attackleft");
            animator.Play("attackleft", 1, 0f);
            waitTime = GetSpecifiedAnimationClipLength("attackleft");
        }
        if (attack[2] == true)
        {
            tanfancheck.nowattack = "up";
            //animator.SetTrigger("attackup");
            animator.Play("attackup", 1, 0f);
            waitTime = GetSpecifiedAnimationClipLength("attackup");
        }
        if (attack[3] == true)
        {
            tanfancheck.nowattack = "down";
           // animator.SetTrigger("attackdown");
            animator.Play("attackdown", 1, 0f);
            waitTime = GetSpecifiedAnimationClipLength("attackdown");
        }
        if (attack[4] == true)
        {
            tanfancheck.nowattack = "right";
           // animator.SetTrigger("attackright");
            animator.Play("attackright", 1, 0f);
            waitTime = GetSpecifiedAnimationClipLength("attackright");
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
            Debug.Log(num);
            return State.Success;
        }
    }
    public float GetSpecifiedAnimationClipLength(string targetClipName)
    {
       
        // 2. 遍历Animator控制器中的所有Animation Clip，匹配名称
        AnimationClip[] allClips = animator.runtimeAnimatorController.animationClips;
        foreach (AnimationClip clip in allClips)
        {
            if (clip.name == targetClipName)
            {
                Debug.Log($"找到动画片段 {targetClipName}，原始长度：{clip.length} 秒");
                return clip.length; // 返回原始长度，无失真
            }
        }

        // 3. 未找到目标动画
        Debug.LogWarning($"未在Animator控制器中找到动画片段 {targetClipName}");
        return 0f;
    }
}