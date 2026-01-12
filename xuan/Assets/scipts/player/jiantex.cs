using UnityEngine;

public class jiantex : MonoBehaviour
{
    public bool isDefending; // 防御状态（手动/玩家脚本控制）
    public GameObject txdian;
    public texiao texiao;
    // 物理碰撞触发
    private void OnTriggerEnter(Collider collision)
    {
        print("5555555555555555");
        if (isDefending && collision.gameObject.CompareTag("enemyweapon"))
        {
            texiao.SpawnEffect(0, txdian.transform.position);
            isDefending = false;
            
        }
    }
}