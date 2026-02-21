using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ability : MonoBehaviour
{
   public Animator animator;
  public GameObject GameObject;
    Vector3 a;
    public texiao texiao;
    public playerlan playerlan;
    public PlayerHealth health;
    void Start()
    {
    
        animator = GetComponent<Animator>();
       
    }

    // Update is called once per frame
    void Update()
    {
        if (health.currentHealth > 100)
        {
            health.currentHealth = 100;
        }
        if (playerlan.currentHealth > 100)
        {
            playerlan.currentHealth = 100;
        }
        a = GameObject. transform.position;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (playerlan.currentHealth >= 30)
            {
                animator.SetTrigger("ab1");
                GameObject.Find("TPOSE").GetComponent<SwordAttack>().attackDamage = 50;
                playerlan.currentHealth -= 30;
            }
            
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
           if(playerlan.currentHealth >= 30)
            {
                if (health.currentHealth < 100)
                {
                    health.currentHealth += 30;
                    playerlan.currentHealth -= 30;
                }



            }
         
        }
    }
}
