using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    [SerializeField] Image gauge;
    [SerializeField] PlayerStaminaController psc;
    [SerializeField] float waitTime;
    [SerializeField] CanvasGroup canvasGroup;
    private float waitingTime = 0;
    private float alpha;
    [SerializeField] float fadeSpeed;
    void Start()
    {
        alpha = canvasGroup.alpha;//値の取得。最初は透明
    }

    void Update()
    {
        gauge.fillAmount = psc.Stamina / psc.MaxStamina;
        if (psc.CanDash)
        {
            gauge.color = new Color(0, 1, 0, 1);//緑色
        }
        else
        {
            gauge.color = new Color(1, 0, 0, 1);//赤色
        }

        if (psc.Stamina == psc.MaxStamina && alpha > 0)//表示中かつMAX
        {
            waitingTime += Time.deltaTime;
            if (waitingTime >= waitTime)
            {
                //フェードアウト
                alpha = Mathf.MoveTowards(alpha, 0, fadeSpeed * Time.deltaTime);
            }
        }
        else if (waitingTime != 0)
        {
            waitingTime = 0;
        }
        else if (psc.Stamina != psc.MaxStamina)//スタミナ消費中
        {
            alpha = 1;
        }
        canvasGroup.alpha = alpha;//値の反映
    }
}
