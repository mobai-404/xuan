using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SeamlessImageLoop : MonoBehaviour
{
    public float speed = 30f; // 滚动速度（正数向左，负数向右）
    private Image img1;       // 主图片
    private Image img2;       // 拼接的副图片
   public float imgWidth;   // 单张图片宽度

    void Start()
    {
        // 初始化主图片
        img1 = GetComponent<Image>();
        imgWidth = img1.rectTransform.rect.width;

        // 快速创建拼接的副图片（形成长图）
        img2 = new GameObject("Img2").AddComponent<Image>();
        img2.sprite = img1.sprite;
        img2.rectTransform.SetParent(img1.rectTransform.parent);
        img2.rectTransform.anchoredPosition = new Vector2(imgWidth, img1.rectTransform.anchoredPosition.y);
        img2.rectTransform.sizeDelta = img1.rectTransform.sizeDelta;
        img2.rectTransform.anchorMin = img1.rectTransform.anchorMin;
        img2.rectTransform.anchorMax = img1.rectTransform.anchorMax;
        img2.rectTransform.localScale = img1.rectTransform.localScale;
     
    }

    void Update()
    {
        // 两张图同步平移
        img1.rectTransform.anchoredPosition -= new Vector2(speed * Time.deltaTime, 0);
        img2.rectTransform.anchoredPosition -= new Vector2(speed * Time.deltaTime, 0);

        // 无缝重置：移出视野就瞬移到另一侧
        if (img1.rectTransform.anchoredPosition.x <= -imgWidth)
            img1.rectTransform.anchoredPosition += new Vector2(imgWidth * 2, 0);
        if (img2.rectTransform.anchoredPosition.x <= -imgWidth)
            img2.rectTransform.anchoredPosition += new Vector2(imgWidth * 2, 0);
    }

    // 销毁时清理副图片，避免残留
    void OnDestroy()
    {
        if (img2 != null) Destroy(img2.gameObject);
    }
}