using UnityEngine;

public class SwordAttack : MonoBehaviour
{
    [Tooltip("每次攻击造成的伤害值")]
    public int attackDamage = 20;

    [Tooltip("攻击冷却时间（防止一次攻击多次判定）")]
    public float attackCooldown = 0.5f;

    private float cooldownTimer = 0f;
    private bool isAttacking = false;

    void Update()
    {
        // 更新冷却计时器
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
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


        print(enemy.name);
            enemyHealth.TakeDamage(attackDamage);
        

          
            // 进入冷却状态，防止一次攻击多次扣血
            cooldownTimer = attackCooldown;
        
    }

    // 外部调用：开始攻击（由玩家输入或动画事件触发）
   /* public void StartAttack()
    {
        isAttacking = true;
    }*/

    // 外部调用：结束攻击（由动画事件触发，防止攻击判定持续生效）
    public void EndAttack()
    {
        isAttacking = false;
    }
}