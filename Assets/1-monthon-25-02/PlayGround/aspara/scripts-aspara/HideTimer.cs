using UnityEngine;
using UnityEngine.UI;

public class HideTimer : MonoBehaviour
{
    [SerializeField] Slider hideSlider;
    private PlayerXController pxc;
    [SerializeField] CanvasGroup canvasGroup;
    private float alpha;
    private GameObject hidingSpace;
    void Start()
    {
        pxc = FindFirstObjectByType<PlayerXController>();
        hideSlider.value = 1;
        alpha = canvasGroup.alpha;
        alpha = 0;
        hidingSpace = transform.parent.parent.gameObject;
    }

    void Update()
    {
        if (pxc.HidingSpace == hidingSpace)
        {
            if (alpha == 0)
            {
                alpha = 1;//ゲージを表示する
            }
            hideSlider.value = (pxc.HideableTime - pxc.HidingTime) / pxc.HideableTime;
        }
        else if (alpha != 0)
        {
            alpha = 0;//ゲージを消す
        }
        canvasGroup.alpha = alpha;//値の反映
    }
}
