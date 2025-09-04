using UnityEngine;
using UnityEngine.UI;

public class XUI : MonoBehaviour
{
    [SerializeField] Image backGround;
    [SerializeField] CanvasGroup canvasGroup;
    private float alpha;
    private PlayerXController pxc;
    void Start()
    {
        pxc = FindFirstObjectByType<PlayerXController>();
        alpha = canvasGroup.alpha;//値の取得。最初は透明
    }

    void Update()
    {
        if (!GameManager.Instance.isGameOver)
        {
            //Xボタンが効く何かに触れている時
            if (pxc.IsXAvaliable())
            {
                if (alpha == 0)
                {
                    alpha = 1;//Xボタンを表示する
                }
                if (pxc.XAction.IsPressed())
                {
                    backGround.color = new Color(0.4f, 0.4f, 0.4f, 1f);
                }
                else
                {
                    backGround.color = new Color(0.7f, 0.7f, 0.7f, 1f);
                }
            }
            else if (alpha != 0)
            {
                alpha = 0;//Xボタンを消す
            }
            canvasGroup.alpha = alpha;//値の反映
        }
    }
}
