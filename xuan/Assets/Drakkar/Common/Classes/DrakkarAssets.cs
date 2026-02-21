using UnityEditor;
using UnityEngine;

namespace Drakkar
{
    /// <summary>
    /// Drakkar 资源相关的编辑器菜单工具
    /// </summary>
    public static class DrakkarAssets
    {
        // 菜单栏路径：Tools/Drakkar/Other Drakkar Assets
        // 添加优先级参数（1000），避免菜单排序混乱；设置validate函数确保菜单始终可用
        [MenuItem("Tools/Drakkar/Other Drakkar Assets", false, 1000)]
        internal static void OpenDrakkarAssetsUrl()
        {
            try
            {
                // 打开指定的 Asset Store 发布者链接
                Application.OpenURL("https://assetstore.unity.com/publishers/108531");
                Debug.Log("成功打开 Drakkar 资源商店链接");
            }
            catch (System.Exception e)
            {
                // 捕获异常并提示，避免编辑器无响应
                Debug.LogError($"打开链接失败：{e.Message}");
                EditorUtility.DisplayDialog("错误", "无法打开链接，请检查网络或链接是否正确！", "确定");
            }
        }

        // 验证菜单是否可用（始终返回true，确保菜单不会变灰）
        [MenuItem("Tools/Drakkar/Other Drakkar Assets", true)]
        private static bool ValidateOpenDrakkarAssetsUrl()
        {
            return true;
        }
    }
}