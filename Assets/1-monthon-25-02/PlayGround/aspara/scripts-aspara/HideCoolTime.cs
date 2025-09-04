using UnityEngine;
using UnityEngine.UI;

public class HideCoolTime : MonoBehaviour
{
    [SerializeField] Slider coolTimeSlider;
    private PlayerXController pxc;
    [SerializeField] CanvasGroup canvasGroup;
    private float alpha;
    private GameObject selectedSpace;
    void Start()
    {
        pxc = FindFirstObjectByType<PlayerXController>();
        alpha = canvasGroup.alpha;
        alpha = 0;
        selectedSpace = transform.parent.parent.gameObject;
    }

    void Update()
    {
        if (pxc.HideSpace == selectedSpace && pxc.CoolTime != 0)
        {
            if (alpha == 0)
            {
                alpha = 1;//ゲージを表示する
            }
            coolTimeSlider.value = pxc.CoolTime / pxc.hideCoolTime;
        }
        else if (alpha != 0)
        {
            alpha = 0;//ゲージを消す
        }
        canvasGroup.alpha = alpha;//値の反映
    }
}
