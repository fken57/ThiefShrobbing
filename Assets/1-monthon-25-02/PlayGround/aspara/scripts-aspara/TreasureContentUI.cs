using UnityEngine;
using UnityEngine.UI;

public class TreasureContentUI : MonoBehaviour
{
    private PlayerXController pxc;
    private Image contentImage;
    [SerializeField] CanvasGroup canvasGroup;
    private float alpha;
    [SerializeField] float fadeSpeed;
    [SerializeField] Rigidbody2D rb2d;
    void Start()
    {
        pxc = FindFirstObjectByType<PlayerXController>();
        var target = transform.Find("Canvas/Content");
        contentImage = target.GetComponent<Image>();
        contentImage.sprite = pxc.CurrentContent.GetComponent<Image>().sprite;
        alpha = canvasGroup.alpha;//値の取得。最初は透明
    }

    void Update()
    {
        //上昇
        rb2d.linearVelocityY = 0.2f;
        //フェードアウト
        alpha = Mathf.MoveTowards(alpha, 0, fadeSpeed * Time.deltaTime);
        if (alpha == 0)
        {
            Destroy(this);
        }
        canvasGroup.alpha = alpha;//値の反映
    }
    
}
