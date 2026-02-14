using UnityEngine;
using System.Collections; // 引入协程命名空间
using UnityEngine.UI;
using TheKiwiCoder;
public class playerlan: MonoBehaviour
{
    public float currentHealth = 100;  // 当前血量
    public bool die = false;         // 死亡动画触发标志
    private float deathTimer = 0f;   // 死亡倒计时器
    public Animator a1;
   
    public Slider healthSlider;


    private void Start()
    {
        healthSlider.value = currentHealth;
    }
    void Update()
    {
       
        healthSlider.value = currentHealth;
       
    } 
    // 外部调用扣血方法
    public void TakeDamage(int damage)
    {
        if (!die)  // 已经死亡后不再扣血
        {


         

            currentHealth -= damage;
        
            // 启动协程，0.5秒后将hurt设为3

        }
    }

   
    IEnumerator Reset(float delay)
    {
        
        yield return new WaitForSeconds(delay); // 等待指定时间
        print("asdaddddddddddd");
        a1.SetLayerWeight(3, 0);
       
    }
}