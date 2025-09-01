using UnityEngine;

public class TreasureBase : MonoBehaviour
{
    [SerializeField] float openingTime;
    [SerializeField] int value;
    [SerializeField] GameObject treasureUI;
    private PlayerXController player;
    protected virtual void Start()
    {
        treasureUI.SetActive(false);
        player = FindObjectOfType<PlayerXController>();
        player.OnTreasureEntered += HandleTreasureEntered;//イベントを購読。イベントが発火されたら以下のHandleを実行
        player.OnTreasureExited += HandleTreasureExited;
        Debug.Log("購読しています");
    }

    void Update()
    {

    }
    public float GetOpeningTime()
    {
        return openingTime;
    }
    public int GetValue()
    {
        return value;
    }
    void HandleTreasureEntered(TreasureBase treasure)
    {
        if (treasure == this)
        {
            treasureUI.SetActive(true);
        }
    }
    void HandleTreasureExited(TreasureBase treasure)
    {
        if (treasure == this)
        {
            treasureUI.SetActive(false);
        }
    }
}
