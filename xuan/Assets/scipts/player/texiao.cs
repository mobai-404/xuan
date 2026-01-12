using UnityEngine;

public class texiao : MonoBehaviour
{
    // 需要生成的特效预制体
    public GameObject[] effectPrefab;

    // 生成特效（可通过代码调用/按键触发）
    private void Update()
    {
        // 按空格键生成特效（仅保留最基础的触发方式，可自行删除/替换）
        
          
        }
    

    // 核心生成逻辑
    public void SpawnEffect(int i,Vector3 a)
    {

      
        // 生成特效（使用人物的旋转）
        Instantiate(effectPrefab[i], a,Quaternion.Euler(90,0, 90));
    }
}
