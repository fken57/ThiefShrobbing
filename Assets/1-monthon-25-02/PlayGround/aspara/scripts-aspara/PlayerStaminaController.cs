using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStaminaController : MonoBehaviour
{
    private float stamina;//値格納用
    public float Stamina
    {
        get => stamina;//外部からstaminaを取得する
        private set => stamina = Mathf.Clamp(value, 0, maxStamina);//内部でstaminaを制限する
    }
    [SerializeField] float maxStamina;//内部処理用の変数
    public float MaxStamina => maxStamina;//値の取得用プロパティ
    [SerializeField] float consumeAmount;
    [SerializeField] float recoverAmount;
    public bool CanDash { get; private set; }
    public bool IsDashing { get; set; }
    void Start()
    {
        Stamina = maxStamina;
        CanDash = true;
    }

    void Update()
    {
        if (IsDashing && CanDash)
        {
            //ダッシュ中の処理
            Stamina -= consumeAmount * Time.deltaTime;
            if (Stamina == 0)
            {
                //スタミナ切れ処理
                CanDash = false;
            }
        }
        else
        {
            //スタミナ回復処理
            Stamina += recoverAmount * Time.deltaTime;
            if (CanDash == false && Stamina == maxStamina)
            {
                //ダッシュ復活
                CanDash = true;
            }
        }
        Debug.Log(Stamina);
    }
}
