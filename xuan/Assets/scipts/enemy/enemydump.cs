using UnityEngine;
using UnityEngine.AI;

public class enemydump : MonoBehaviour
{
    public bool dump; // 触发上升的开关（在Inspector勾选即可触发）
    [Header("核心参数（可直接在面板修改）")]
    public float riseHeight = 0.5f;      // 升起的高度（替代原targetValue）
    public float riseDuration = 0.5f;    // 上升耗时（秒），可自定义
    public float stayDuration = 0;    // 停在最高点的时间（秒），0则无停顿
    public float fallDuration = 0.8f;      // 下降耗时（秒），可自定义
    public NavMeshAgent agent;

    // 内部状态标记
    private enum EnemyState { Idle, Rising, Staying, Falling }
    private EnemyState currentState = EnemyState.Idle;
    private float stateTimer = 0;        // 各阶段的计时器

    private void Start()
    {
        // 自动获取NavMeshAgent，避免手动赋值
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // 1. 触发上升（仅在闲置状态时生效）
        if (dump && currentState == EnemyState.Idle)
        {
            currentState = EnemyState.Rising;
            stateTimer = 0;
            dump = false; // 触发后自动关闭，避免重复执行
        }

        // 2. 上升阶段
        if (currentState == EnemyState.Rising)
        {
            stateTimer += Time.deltaTime;
            // 计算上升进度（0-1），Clamp01防止超出范围
            float progress = Mathf.Clamp01(stateTimer / riseDuration);
            // 线性插值：从0升到目标高度
            agent.baseOffset = Mathf.Lerp(0, riseHeight, progress);

            // 上升完成，切换到停留阶段
            if (progress >= 1f)
            {
                currentState = EnemyState.Staying;
                stateTimer = 0;
                // 强制设为目标高度，避免浮点精度误差
                agent.baseOffset = riseHeight;
            }
        }

        // 3. 停留阶段（可通过stayDuration调整，0则无停留）
        if (currentState == EnemyState.Staying)
        {
            stateTimer += Time.deltaTime;
            // 停留时间到，切换到下降阶段
            if (stateTimer >= stayDuration)
            {
                currentState = EnemyState.Falling;
                stateTimer = 0;
            }
        }

        // 4. 下降阶段
        if (currentState == EnemyState.Falling)
        {
            stateTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(stateTimer / fallDuration);
            // 线性插值：从目标高度降回0
            agent.baseOffset = Mathf.Lerp(riseHeight, 0, progress);

            // 下降完成，回到闲置状态
            if (progress >= 1f)
            {
                currentState = EnemyState.Idle;
                // 强制归0，避免浮点精度问题
                agent.baseOffset = 0;
            }
        }
    }

    // 可选：在Inspector面板显示当前状态（方便调试）
    private void OnDrawGizmosSelected()
    {
        UnityEditor.EditorGUI.LabelField(
            new Rect(transform.position + Vector3.up * 1.5f, new Vector2(100, 20)),
            "当前状态：" + currentState.ToString()
        );
    }
}