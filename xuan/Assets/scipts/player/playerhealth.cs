using UnityEngine;
using UnityEngine.UI;
public class PlayerHealth : MonoBehaviour
{
    public float currentHealth = 100;
    private Animator anim;
    public move move;
    public Slider healthSlider;
    private bool isInvulnerable; // 无敌标记
    public texiao texiao;   
    public jiantex jiantex;
    public  GameObject txdian;
    public bool tanfan;
    private AudioSource _audioSource;
    public AudioClip[] audioClips;
    void Start()
    {

        _audioSource = GetComponent<AudioSource>();

        healthSlider.value = currentHealth;
        anim = GetComponent<Animator>();
        move = GetComponent<move>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        // 只在非无敌且碰到敌人武器时触发
        if (collision.CompareTag("enemyweapon") && !isInvulnerable)
        {
            isInvulnerable = true; // 开启无敌
            Invoke("CancelInvulnerable", 0.5f); // 0.5秒后取消无敌
            anim.SetBool("hit1", false);
            anim.SetBool("hit2", false);
            anim.SetBool("hit3", false);
            move.enabled = false;
            if (anim.GetCurrentAnimatorStateInfo(0).IsName("BLOCK"))
            {
                if (tanfan)
                {
                    int randomIndex = Random.Range(0, audioClips.Length);
                   
                 _audioSource.PlayOneShot(audioClips[randomIndex], 1);
                    Time.timeScale = 0.2f;
                    anim.SetTrigger("afterblock");
                    texiao.SpawnEffect(0, txdian.transform.position);
                    Invoke("ResetHitAnim", 0.5f);
                }
                else
                {
                    TakeDamage(20);
                    anim.SetTrigger("hurt");
                    Invoke("ResetHitAnim", 0.5f);
                }
            }
            else
            {
                TakeDamage(20);
                anim.SetTrigger("hurt");
                Invoke("ResetHitAnim", 0.5f);
            }
           
            
        }
    }

    // 取消无敌状态
    private void CancelInvulnerable()
    {
        isInvulnerable = false;
    }

    public void TakeDamage(float damage)
    {
        // 血量不低于0
        currentHealth = Mathf.Max(0, currentHealth - damage);
        // 更新血条
        healthSlider.value = currentHealth;
    }
    private void ResetHitAnim()
    {
     
        move.enabled = true;
    }

    // 保留原有的动画层权重逻辑（如果不需要可直接删除）
    void Update()
    {
        var state = anim.GetCurrentAnimatorStateInfo(1);
        anim.SetLayerWeight(1, state.IsName("NOMAL") ? 0 : 1);
        if (Time.timeScale < 1f)
        {
            Time.timeScale += 1f*Time.deltaTime;

        }
    }
}