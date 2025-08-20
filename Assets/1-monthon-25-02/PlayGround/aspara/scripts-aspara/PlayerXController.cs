using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerXController : MonoBehaviour
{
    [SerializeField] Transform[] XCheckers;
    private TreasureBase currentTreasure = null;
    InputAction stealAction;
    private float stealTime = 0;
    private GameObject HideSpace = null;//隠れ場所の検知用
    private GameObject HidingSpace = null;//隠れている場所。スプライト変更したい時はこっち使ってね
    private bool isHiding = false;
    private Vector2 HidePosition;
    private float hidingTime = 0;
    Rigidbody2D rb2d;
    [SerializeField] float hideableTime;
   void Start()
    {
        stealAction = InputSystem.actions["Interact"];
        rb2d = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        StealTreasure();
        PlayerHide();
    }
    void StealTreasure()
    {
        //長押しの処理
        currentTreasure = GetCurrentTreasure();
        if (currentTreasure != null && stealAction.IsPressed())
        {
            stealTime += Time.deltaTime;
            Debug.Log(stealTime);
            //Treasureを盗む処理
            if (stealTime >= currentTreasure.GetOpeningTime())
            {
                //後でスコア処理追加<<追加しました
                //currentTreasureのvalueをtreasureScoreに格納
                int treasureScore = currentTreasure.GetValue();
                //ScoreManagerのAddScoreを呼び出し
                ScoreManager.Instance.AddScore(treasureScore);
                Debug.Log(ScoreManager.Instance.sumScore);
                Destroy(currentTreasure.gameObject);
                stealTime = 0;
                currentTreasure = null;
            }
        }
        else
        {
            stealTime = 0;
        }
    }
    //判定に触れたTreasureのTreasureBaseを取得
    TreasureBase GetCurrentTreasure()
    {
        var mask = 1 << LayerMask.NameToLayer("Treasure");
        foreach (var checker in XCheckers)
        {
            var collider = Physics2D.OverlapPoint(checker.position, mask);
            if (collider != null)
            {
                return collider.GetComponent<TreasureBase>();
            }
        }
        return null;
    }
    void PlayerHide()
    {
        HideSpace = GetHideSpace();
        //隠れる処理。隠れるボタンと盗むボタンは同じなのでstealActionになってます
        if (HideSpace != null && stealAction.WasPressedThisFrame())
        {
            Debug.Log("隠れる処理を実行します");
            //プレイヤーの位置座標を取得
            HidePosition = transform.position;
            //隠れ中は物理演算を無効化する
            rb2d.simulated = false;
            //プレイヤーを遠くへ飛ばす
            transform.position = new Vector3(1000, 1000, 0);
            isHiding = true;
            HidingSpace = HideSpace;
            HideSpace = null;
            //ここにHidingSpaceのスプライト変更処理（するなら）を記述
            //WasPressedThisFrameの影響で同フレーム内に隠れ解除も動いてしまうので、一旦return
            return;
        }
        if (isHiding)
        {
            //隠れ時間を加算
            hidingTime += Time.deltaTime;
            //時間制限か隠れ中のX入力で隠れ解除、元の位置に戻す
            if (hidingTime >= hideableTime || stealAction.WasPressedThisFrame())
            {
                isHiding = false;
                hidingTime = 0;
                transform.position = HidePosition;
                //物理演算を有効化
                rb2d.simulated = true;
                //ここにもHidingSpaceのスプライト変更処理を記述？
                HidingSpace = null;
            }
        }
    }
    //隠れるオブジェクトの取得
    GameObject GetHideSpace()
    {
        var mask = 1 << LayerMask.NameToLayer("Hideable");
        foreach (var checker in XCheckers)
        {
            var collider = Physics2D.OverlapPoint(checker.position, mask);
            if (collider != null)
            {
                return collider.gameObject;
            }
        }
        return null;
    }
}
