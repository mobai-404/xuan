using UnityEngine;

public class pmtx : MonoBehaviour
{
    public GameObject ps;

    void Start()
    {
        // 获取粒子系统组件
   
    }

    // 每帧检测按键，一键控制播放/暂停切换
  
 public   void play()
    {
        if (ps.activeSelf == true) // 如果正在播放，就暂停
        {
            ps.SetActive(false);
        }
        else // 如果暂停/停止，就播放
        {
            ps.SetActive(true);
        }
    }
}