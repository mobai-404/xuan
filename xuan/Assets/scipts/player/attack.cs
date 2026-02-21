using UnityEngine;
using System.Collections;
public class SwordAttack : MonoBehaviour
{
    [Tooltip("每次攻击造成的伤害值")]
    public int attackDamage = 20;

    [Tooltip("攻击冷却时间（防止一次攻击多次判定）")]
    public float attackCooldown = 0.5f;

    private float cooldownTimer = 0f;
    private bool isAttacking = false;
    bool time = false;
    public texiao texiao;
    void Update()
    {
        // 更新冷却计时器
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
        if (time)
        {
            if (Time.timeScale < 1f)
            {
                Time.timeScale += 5f * Time.deltaTime;

            }
        }

        if (Time.timeScale >= 1f)
        {
            time = false;
        }
    }

    // 剑的碰撞体需要勾选IsTrigger
    private void OnTriggerEnter(Collider other)
    {

        // 检查是否碰撞到敌人、不在冷却中且处于攻击状态
        if (other.CompareTag("enemy") && cooldownTimer <= 0)
        {
            print("isattack");
            AttackEnemy(other.gameObject);
        }
        
    }

    // 攻击敌人逻辑
    private void AttackEnemy(GameObject enemy)
    {
        // 获取敌人的血量控制器
        health enemyHealth = enemy.GetComponent<health>();
        // 获取敌人的动画组件
        Animator enemyAnimator = enemy.GetComponent<Animator>();
        enemyAnimator.Play("idle", 1, 0f);
        Time.timeScale = 0.2f;
        time = true;
         Vector3 ad= enemy.GetComponent<Transform>().position;
        texiao.SpawnEffect(3,ad );
            enemyHealth.TakeDamage(attackDamage);
   


        // 进入冷却状态，防止一次攻击多次扣血
        cooldownTimer = attackCooldown;
        
    }

    IEnumerator ResetHurtAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // 等待指定时间
      
    }
    public void EndAttack()
    {
        isAttacking = false;
    }
}