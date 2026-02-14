// 必须导入这个命名空间，否则无法使用SceneManager
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    // 方式1：通过场景名称切换（推荐，不受场景索引顺序影响）
    public void SwitchSceneByName()
    {
        // 核心API：加载指定名称的场景
        SceneManager.LoadScene("game");
    }

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            SwitchSceneByName();


        }
    }

}