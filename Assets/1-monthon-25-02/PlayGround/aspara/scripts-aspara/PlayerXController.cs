using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerXController : MonoBehaviour
{
    [SerializeField] Transform[] XCheckers;
    private TreasureBase currentTreasure = null;
    InputAction stealAction;
    private float stealTime = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stealAction = InputSystem.actions["Interact"];
    }

    // Update is called once per frame
    void Update()
    {
        StealTreasure();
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
                //後でスコア処理追加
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
}
