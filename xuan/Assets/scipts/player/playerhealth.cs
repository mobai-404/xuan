using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;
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
    public pmtx pmtx;
    public ThirdPersonCamera ThirdPersonCamera;
    public enemypower enemypower;
    public int tanfanzhi = 1;
    public float tanfantime;
    bool time = false;
    public die die;
    public PlayableDirector director;
    public Vector3 targetPosition = new Vector3(-0.006f, 0, -0.258f);
    public Vector3 targetPosition1 = new Vector3(0f, -0.1f, 0.69f);
    public GameObject a4;
  public  GameObject A1;
   public GameObject A2;
      public  GameObject A3;
    void Start()
    {

        _audioSource = GetComponent<AudioSource>();

        healthSlider.value = currentHealth;
        anim = GetComponent<Animator>();
        move = GetComponent<move>();
    }

    private void OnTriggerEnter(Collider collision)
    {
      
        if (collision.CompareTag("enemyweapon") && !isInvulnerable)
        {
            isInvulnerable = true; // 开启无敌
            Invoke("CancelInvulnerable", 0.3f); // 0.5秒后取消无敌
            anim.SetBool("hit1", false);
            anim.SetBool("hit2", false);
            anim.SetBool("hit3", false);
            move.enabled = false;
            if (anim.GetCurrentAnimatorStateInfo(0).IsName("BLOCK"))
            {
                if (tanfan)
                {
                    ThirdPersonCamera.tanfan = true;
                  
                    int randomIndex = Random.Range(0, audioClips.Length);
                   
                 _audioSource.PlayOneShot(audioClips[randomIndex], 1);
                    Time.timeScale = 0.2f;
                    time = true;
                    anim.SetTrigger("afterblock");
                    texiao.SpawnEffect(0, txdian.transform.position);
                    texiao.SpawnEffect(2, txdian.transform.position);
                    Invoke("ResetHitAnim", 0.5f);
                    Invoke("ResetHitAnimtx", 0.5f);
                    enemypower.TakeDamage(tanfanzhi );
                    tanfanzhi *= 2;
                    tanfantime = Time.time;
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
    private void ResetHitAnimtx()
    {
      
     
    }

   void end()
    {


        GameObject.Find("die").GetComponent<die>().StartDeadProcess();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)) {
          

        }
       if(enemypower.currentHealth <= 0)
        {
            tanfanzhi = 1;
        }


        healthSlider.value = currentHealth;
        var state = anim.GetCurrentAnimatorStateInfo(1);
        anim.SetLayerWeight(1, state.IsName("NOMAL") ? 0 : 1);
        if (time) { 
            if (Time.timeScale < 1f)
            {
                Time.timeScale += 1f * Time.deltaTime;

            }
    }
        if (Time.timeScale >= 1f)
        {
            time = false;
        }
            if (Time.time-tanfantime >= 3)
        {

            tanfanzhi = 10;
        }
        if (currentHealth <= 0) {
            Time.timeScale = 1f;
            a4.SetActive(false);
            A1.SetActive(false);
          A2.SetActive(true);
           A3.SetActive(true);
            GameObject.Find("Main Camera").GetComponent<ThirdPersonCamera>().enabled = false;
            GameObject.Find("Main Camera").GetComponent<suo>().enabled = false;
            GameObject.Find("Main Camera").GetComponent<Animator>().enabled = true;

            director.Stop();
            director.time = 0;
            director.Evaluate();//同步初始帧
            director.Play();

          
           
            currentHealth = 10;

        }

    }

}