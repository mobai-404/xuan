using UnityEngine;
using System.Collections; // 引入协程命名空间
using UnityEngine.UI;
using UnityEngine.Playables;
public class health : MonoBehaviour
{
    public float currentHealth = 100;  // 当前血量
    public bool die = false;         // 死亡动画触发标志
    private float deathTimer = 0f;   // 死亡倒计时器
    public Animator a1;
    public find find;
    public Slider healthSlider;
    public suo suo;
    public PlayableDirector director;
   public GameObject saki222;
    public GameObject TPOSE2;
    private void Start()
    {
        healthSlider.value = currentHealth;
    }
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.G))
        {
            TriggerDeath();
        }
        healthSlider.value = currentHealth;
        if (a1.GetCurrentAnimatorStateInfo(2).IsName("idle"))
        {
           a1.SetLayerWeight(2, 0);
            if (find != null)
            {
                find.enabled = true;
            }
          
        }
        else
        {
            if (find != null)
            {
                find.enabled = false;
            }
            a1.SetLayerWeight(2, 1); 
        }
        
        if (currentHealth <= 0 && !die)
        {
            TriggerDeath();
        }

        // 如果已经死亡，开始倒计时销毁
        if (die)
        {
            deathTimer += Time.deltaTime;
            if (deathTimer >= 5f)
            {
                Destroy(gameObject);  // 5秒后销毁尸体
            }
        }
    }

    // 触发死亡状态
    void TriggerDeath()
    {
        Time.timeScale = 1f;
        a1.enabled = false;
        enemyattack enemyattack = GetComponent<enemyattack>();
        find find = GetComponent<find>();   
        enemyattack.enabled = false;
       
       
        suo.UnlockTarget();
        GameObject.Find("TPOSE").SetActive(false);
        GameObject.Find("saki22").SetActive(false);
       saki222.SetActive(true);
       TPOSE2 .SetActive(true);
        GameObject.Find("Main Camera").GetComponent<ThirdPersonCamera>().enabled = false;
        GameObject.Find("Main Camera").GetComponent<suo>().enabled = false;
        GameObject.Find("Main Camera").GetComponent<Animator>().enabled = true;

        director.Stop();
        director.time = 0;
        director.Evaluate();//同步初始帧
        director.Play();



        currentHealth = 10;
    
    }

    // 外部调用扣血方法
    public void TakeDamage(int damage)
    {
        if (!die)  // 已经死亡后不再扣血
        {
            a1.SetTrigger("nomal");
            int i = Random.Range(1, 4);
            a1.SetInteger("hurt", i);
            print(i);
            currentHealth -= damage;
            currentHealth = Mathf.Max(currentHealth, 0);  // 确保血量不会小于0

            // 启动协程，0.5秒后将hurt设为3
            StartCoroutine(ResetHurtAfterDelay(0.5f));
        }
    }

    // 协程：延迟指定时间后重置hurt参数
    IEnumerator ResetHurtAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // 等待指定时间
        a1.SetInteger("hurt", 0); // 延迟后设置为3
    }
}