#if UNITY_EDITOR
using UnityEditor.Rendering.LookDev;
using UnityEditor.Tilemaps;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;

public class PlayerXController : MonoBehaviour
{
    [SerializeField] Transform[] XCheckers;
    private TreasureBase currentTreasure = null;
    private TreasureBase lastTreasure = null;//前フレームで触れていた宝
    public InputAction XAction;
    public float StealTime { get; private set; }
    public GameObject HideSpace { get; private set; }//隠れ場所の検知用
    public GameObject HidingSpace { get; private set; }//隠れている場所。スプライト変更したい時はこっち使ってね
    private bool isHiding = false;
    private Vector2 HidePosition;
    public float HidingTime { get; private set; }
    Rigidbody2D rb2d;
    public float HideableTime;
    private GameObject ExitObject = null;//プレイヤーが触れているExitオブジェクト
    public event Action<TreasureBase> OnTreasureEntered;//宝に触れたイベント
    public event Action<TreasureBase> OnTreasureExited;//宝から離れたイベント
    [SerializeField] AudioClip PlayerHideSE;
    [SerializeField] AudioClip PlayerStealSE;
    [SerializeField] GameObject stealVFX;
    [SerializeField] GameObject hideVFX;
    public float RequiredTime { get; private set; }//外部からの取得用
    public GameObject CurrentContent { get; private set; }
    [SerializeField] GameObject treasureContent;
    public float hideCoolTime;
    public float CoolTime { get; private set; }
    public Vector3 CurrentTreasurePos { get; private set; }
    public int currentTreasureCount;
    public int lastTreasureCount;
    private GameObject currentTrap = null;
    private float trapDestroyTime = 0;
    [SerializeField] float requiredTrapTime;
    private float healCoolTime = 0;
    [SerializeField] float requiredHealTime;
    [SerializeField] int healAmount;
    void Start()
    {
        XAction = InputSystem.actions["Interact"];
        rb2d = GetComponent<Rigidbody2D>();
        HideSpace = null;
        HidingSpace = null;
        HidingTime = 0;
        StealTime = 0;
        CoolTime = 0;
    }
    void Update()
    {
        if (!GameManager.Instance.isGameOver)
        {
            lastTreasure = currentTreasure;//前フレームの宝を代入
            DecideXTarget();
            StealTreasure();
            PlayerHide();
            Exit();
            IsXAvaliable();
            DestroyTrap();
        }
    }
    void StealTreasure()
    {
        //currentTreasure = GetCurrentTreasure();
        if (currentTreasure != lastTreasure)//宝の更新発生
        {
            if (currentTreasure != null && lastTreasure != null)//判定している宝の変更
            {
                Debug.Log("判定している宝の変更");
                OnTreasureExited?.Invoke(lastTreasure);
                OnTreasureEntered?.Invoke(currentTreasure);
            }
            else if (lastTreasure != null)//宝が判定から出た
            {
                Debug.Log("宝が判定から出た");
                OnTreasureExited?.Invoke(lastTreasure);
            }
            else//新たに宝が判定に入った
            {
                Debug.Log("新たに宝が判定に入った");
                OnTreasureEntered?.Invoke(currentTreasure);
            }
        }
        //長押しの処理
        if (currentTreasure != null && XAction.IsPressed())
        {
            RequiredTime = currentTreasure.GetOpeningTime();//外部からの取得用
            StealTime += Time.deltaTime;
            Debug.Log(StealTime);
            //Treasureを盗む処理
            if (StealTime >= currentTreasure.GetOpeningTime())
            {
                //後でスコア処理追加<<追加しました
                //currentTreasureのvalueをtreasureScoreに格納
                int treasureScore = currentTreasure.GetValue();
                //ScoreManagerのAddScoreを呼び出し
                ScoreManager.Instance.AddScore(treasureScore);
                //Effect
                var stealEffect = Instantiate(stealVFX, transform.position, Quaternion.identity);
                Destroy(stealEffect, 2);
                //TreasureImageを残存させて見せる処理
                var target = currentTreasure.gameObject.transform.Find("TreasureUI/TreasureCanvas/Bubble/Treasure");
                if (target != null)
                {
                    CurrentContent = target.gameObject;
                    Debug.Log("currentContentを取得");
                }
                else
                {
                    Debug.Log("currentContent取得失敗");
                }
                Instantiate(treasureContent, CurrentContent.transform.position, Quaternion.identity);
                //新たな宝をスポーンさせる処理に繋げる
                CurrentTreasurePos = currentTreasure.transform.position;
                currentTreasureCount -= 1;
                Destroy(currentTreasure.gameObject);
                StealTime = 0;
                currentTreasure = null;

                //盗んだものを取得した時のSEをながす
                AudioManager.Instance.PlaySfx(PlayerStealSE);
            }
        }
        else
        {
            StealTime = 0;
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
        //HideSpace = GetHideSpace();
        //隠れる処理。隠れるボタンと盗むボタンは同じなのでstealActionになってます>>stealActionからXActionに名称変更
        if (HideSpace != null && XAction.WasPressedThisFrame() && CoolTime == 0)
        {
            Debug.Log("隠れる処理を実行します");
            //Effect処理
            var hideEffect = Instantiate(hideVFX, transform.position, Quaternion.identity);
            Destroy(hideEffect, 2);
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

            //かくれたときのSEをながす
            AudioManager.Instance.PlaySfx(PlayerHideSE);
            //WasPressedThisFrameの影響で同フレーム内に隠れ解除も動いてしまうので、一旦return
            return;
        }
        if (isHiding)
        {
            //隠れ時間を加算
            HidingTime += Time.deltaTime;
            //heal時間を加算
            healCoolTime += Time.deltaTime;
            if (healCoolTime >= requiredHealTime - 0.01)//0.01はHideableTime間にhealAmount/s回復できるような間隔調整
            {
                HPManager.Instance.currentHP = Mathf.Clamp(HPManager.Instance.currentHP + healAmount, 0, HPManager.Instance.maxHP);
                healCoolTime = 0;
            }
            //時間制限か隠れ中のX入力で隠れ解除、元の位置に戻す
            if (HidingTime >= HideableTime || XAction.WasPressedThisFrame())
            {
                Debug.Log("出現処理を実行します");
                CoolTime = hideCoolTime;
                isHiding = false;
                HidingTime = 0;
                healCoolTime = 0;
                transform.position = HidePosition;
                //物理演算を有効化
                rb2d.simulated = true;
                //ここにもHidingSpaceのスプライト変更処理を記述？                    
                HidingSpace = null;
            }
        }
        if (CoolTime != 0)
        {
            CoolTime = Mathf.MoveTowards(CoolTime, 0, Time.deltaTime);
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
                return collider.transform.parent.gameObject;
            }
        }
        return null;
    }
    void Exit()
    {
        //ExitObject = GetExitObject();
        if (ExitObject != null && XAction.WasPressedThisFrame())
        {
            Debug.Log("脱出処理を実行します");
            //ScoreManagerのMultiplyScoreを使用してスコアを乗算する。倍率はScoreManagerで管理
            ScoreManager.Instance.MultiplyScore();
            //GameManagerからGameOverを起動。GameOverの挙動ってこれでOK?
            GameManager.Instance.PlayerWin();
        }
    }
    //Exitオブジェクトの取得
    GameObject GetExitObject()
    {
        if (ScoreManager.Instance.sumScore > 0)
        {
            var mask = 1 << LayerMask.NameToLayer("Exit");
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
        else
        {
            return null;
        }
    }
    public bool IsXAvaliable()
    {
        if (currentTreasure != null || HideSpace != null || ExitObject != null || currentTrap != null)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    void DestroyTrap()
    {
        //currentTrap = GetcurrentTrap();
        if (currentTrap != null && XAction.IsPressed())
        {
            Debug.Log("trap");
            trapDestroyTime += Time.deltaTime;
            if (trapDestroyTime >= requiredTrapTime)
            {
                Destroy(currentTrap);
                currentTrap = null;
                trapDestroyTime = 0;
            }
        }
        else
        {
            trapDestroyTime = 0;
        }
    }
    GameObject GetcurrentTrap()
    {
        var mask = 1 << LayerMask.NameToLayer("Trap");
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
    void DecideXTarget()
    {
        if (GetExitObject() != null)
        {
            ExitObject = GetExitObject();
        }
        else if (GetcurrentTrap() != null)
        {
            currentTrap = GetcurrentTrap();
        }
        else if (GetCurrentTreasure() != null)
        {
            currentTreasure = GetCurrentTreasure();
        }
        else if (GetHideSpace() != null)
        {
            HideSpace = GetHideSpace();
        }
        else
        {
            ExitObject = GetExitObject();
            currentTrap = GetcurrentTrap();
            currentTreasure = GetCurrentTreasure();
            HideSpace = GetHideSpace();
        }
    }
}
