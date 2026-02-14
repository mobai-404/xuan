using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations.Rigging;
using UnityEngine.UI;

public class tanfan : MonoBehaviour
{
    public Rig[] rig;
    float targetValue = 0f;
    Animator anim;
    bool off = true;
    public Rig nowrig;
      public move move;
    public tanfancheck tanfancheck;
    public Animator animator;
    void Start()
    {
        anim = GetComponent<Animator>();
        tanfancheck = GameObject.Find("tanfancheck").GetComponent<tanfancheck>();
    }

    // Update is called once per frame
    void Update()
    {
        if (off)
        {

            for (int i = 0; i < rig.Length; i++)
            {if (rig[i].weight != 0)
                {
                    if (nowrig != rig[i])
                    {
                        targetValue = rig[i].weight;
                        targetValue = Mathf.Lerp(targetValue, 0f, 10f * Time.deltaTime);

                        rig[i].weight = targetValue;
                        if (rig[i].weight < 0.1)
                        {
                            rig[i].weight = 0;

                        }
                        if (rig[i].weight == 0)
                        {

                            off = false;
                        }
                    }
                }

            }
          
        }
        if (Input.GetMouseButton(1))
        {
            animator.SetLayerWeight(2, 1);
            move.moveSpeed = 0.2f;
            if (Input.GetKey(KeyCode.W))
            {
                tanfancheck.nowtan = "up";
                rigoff(rig[0]);
                targetValue = rig[0].weight;
                targetValue = Mathf.Lerp(targetValue, 1f, 10f * Time.deltaTime);
                rig[0].weight = targetValue;
            }
            if (Input.GetKeyUp(KeyCode.W))
            {
             
            }
            if (Input.GetKey(KeyCode.D))
            {
                tanfancheck.nowtan = "right";
                rigoff(rig[1]);
                targetValue = rig[1].weight;
                targetValue = Mathf.Lerp(targetValue, 1f, 10f * Time.deltaTime);
                rig[1].weight = targetValue;
            }
            if (Input.GetKeyUp(KeyCode.A))
            {
                
            }
            if (Input.GetKey(KeyCode.A))
            {
                tanfancheck.nowtan = "left";
                rigoff(rig[2]);
                targetValue = rig[2].weight;
                targetValue = Mathf.Lerp(targetValue, 1f, 10f * Time.deltaTime);
                rig[2].weight = targetValue;
            }
            if (Input.GetKeyUp(KeyCode.D))
            {
              
            }
            if (Input.GetKey(KeyCode.S))
            {
                tanfancheck.nowtan = "down";
                rigoff(rig[3]);
                targetValue = rig[3].weight;
                targetValue = Mathf.Lerp(targetValue, 1f, 10f * Time.deltaTime);
                rig[3].weight = targetValue;
            }
            if (Input.GetKeyUp(KeyCode.S))
            {
              
            }

            targetValue = Mathf.Lerp(targetValue, 1f, 0.3f * Time.deltaTime);

            anim.SetBool("block", true);

           

        }
        if (Input.GetMouseButtonUp(1))
        {
            animator.SetLayerWeight(2, 0);
            rigoff(null);
            targetValue = Mathf.Lerp(targetValue, 0f, 0.3f * Time.deltaTime);
            move.moveSpeed = 3f;
            anim.SetBool("block", false);
        }
    }
    void rigoff(Rig rig)
    {
        nowrig = rig;
        off = true;

    }
}
