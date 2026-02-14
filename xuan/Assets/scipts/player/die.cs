using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 死亡屏幕渐变与提示控制脚本
/// </summary>
public class die : MonoBehaviour
{
    [Header("UI引用（拖拽赋值）")]
    public Image blackMask; // 拖拽步骤1创建的BlackMask
    public GameObject deadTip; // 拖拽步骤1创建的DeadTip

    [Header("渐变参数（可调节）")]
    public float fadeSpeed = 1f; // 渐变速度（值越大越快）
    private bool isFading = false; // 渐变中标记
    private Color maskColor; // 遮罩颜色缓存（用于修改Alpha值）
  
    void Start()
    {
        // 初始化：确保遮罩完全透明，死亡提示隐藏
        if (blackMask != null)
        {
            maskColor = blackMask.color;
            maskColor.a = 0;
            blackMask.color = maskColor;
        }
        deadTip.SetActive(false);
    }

    void Update()
    {
        // 只有在渐变状态下，才执行遮罩Alpha值递增
        if (isFading)
        {
            // 逐步增加Alpha值（从0到1）
            maskColor.a += fadeSpeed * Time.deltaTime;
            // 限制Alpha值不超过1（避免超出透明度过范围）
            maskColor.a = Mathf.Clamp01(maskColor.a);
            blackMask.color = maskColor;

            // 当遮罩完全变黑（Alpha=1）时，停止渐变并显示死亡提示
            if (maskColor.a >= 1f)
            {
                isFading = false;
                ShowDeadTip();
            }
        }
    }

    /// <summary>
    /// 启动死亡流程（外部调用：人物死亡时调用此方法）
    /// </summary>
    public void StartDeadProcess()
    {
        // 防止重复触发
        if (isFading) return;

        isFading = true;
        // 可选：暂停游戏音效/动画（根据你的项目需求添加）
        // AudioListener.pause = true;
    }

 
    private void ShowDeadTip()
    {
        deadTip.SetActive(true);
      
    }

    /// <summary>
    /// 可选：重新加载当前场景（重启关卡）
    /// </summary>
    // private void ReloadScene()
    // {
    //     UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    // }
}