using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class end : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {


        Cursor.lockState = CursorLockMode.None;
        // 显示鼠标光标
        Cursor.visible = true;
    }
    public void SwitchSceneByName()
    {
        // 核心API：加载指定名称的场景
        SceneManager.LoadScene("game");
  
        
      
    }
}
  

