using UnityEngine;
public class AvatarCheck : MonoBehaviour
{
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator.avatar.isValid && animator.avatar.isHuman)
        {
            Debug.Log("Avatar配置正常");
        }
        else
        {
            Debug.LogError("Avatar无效，请重新配置");
        }
    }
}