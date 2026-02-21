using UnityEngine;
using System.Collections; // 引入协程命名空间
using UnityEngine.UI;
using TheKiwiCoder;
public class enemypower: MonoBehaviour
{
    public float currentHealth = 100;  // 当前血量
    public bool die = false;         // 死亡动画触发标志
    private float deathTimer = 0f;   // 死亡倒计时器
    public Animator a1;
   
    public Slider healthSlider;
    public BehaviourTreeRunner runner;
    public playerlan playerlan;

    private void Start()
    {
        healthSlider.value = currentHealth;
    }
    void Update()
    {
        if (currentHealth > 100)
        {
            currentHealth = 100;
        }
        currentHealth += 1f * Time.deltaTime;
        healthSlider.value = currentHealth;
        if (currentHealth <= 0)
        {
            
            runner.enabled = false;
            a1.SetBool("injured", true);
            StartCoroutine(ResetHurtAfterDelay(4f));
        }
    } 
    // 外部调用扣血方法
    public void TakeDamage(int damage)
    {
        if (!die)  // 已经死亡后不再扣血
        {

            if (playerlan.currentHealth < 100)
            {
                playerlan.currentHealth += 10;
            }

            currentHealth -= damage;
            a1.SetLayerWeight(3, 1);
            a1.SetTrigger("sakitanfan");
            StartCoroutine(Reset(0.5f));
            // 启动协程，0.5秒后将hurt设为3

        }
    }

    // 协程：延迟指定时间后重置hurt参数
    IEnumerator ResetHurtAfterDelay(float delay)
    {
       
        yield return new WaitForSeconds(delay); // 等待指定时间
        a1.SetBool("injured",false); ; // 延迟后设置为3
        runner.enabled = true;
        currentHealth = 100;
    }
    IEnumerator Reset(float delay)
    {
        
        yield return new WaitForSeconds(delay); // 等待指定时间
        print("asdaddddddddddd");
        a1.SetLayerWeight(3, 0);
       
    }
}