using UnityEngine;

public class texiao : MonoBehaviour
{
    // 特效预制体数组（拖入预制体）
    public GameObject[] effectPrefab;

    // 按数字键1/2快速测试（可删）
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SpawnEffect(0, transform.position);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SpawnEffect(1, transform.position);
    }

    // 核心：生成并播放特效（i=预制体索引，a=生成位置）
    public void SpawnEffect(int i, Vector3 a)
    {
        // 1. 实例化特效（关键：操作实例而非预制体）
        GameObject eff = Instantiate(effectPrefab[i], a, Quaternion.identity);
        // 2. 获取粒子系统并重启
        ParticleSystem ps = eff.GetComponent<ParticleSystem>();
        ps.Stop();
        ps.Clear();
        ps.Play();
        // 3. 播放完自动销毁（按粒子时长计算）
        Destroy(eff, ps.main.duration + ps.main.startLifetime.constant + 0.1f);
    }
}