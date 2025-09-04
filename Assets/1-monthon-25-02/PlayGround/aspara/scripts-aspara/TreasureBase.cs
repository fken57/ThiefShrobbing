using UnityEngine;
using UnityEngine.UI;

public class TreasureBase : MonoBehaviour
{
    [SerializeField] float openingTime;
    [SerializeField] int value;
    [SerializeField] GameObject treasureUI;
    private PlayerXController player;
    [SerializeField] Sprite[] treasureSprites;//インスペクターのリストにイラストを入れてね
    [SerializeField] Image treasureImage;
    private int treasureNum;
    [SerializeField] GameObject treasureVFX;
    private GameObject treasureEffect;
    protected virtual void Start()
    {
        treasureUI.SetActive(false);
        player = FindFirstObjectByType<PlayerXController>();
        player.OnTreasureEntered += HandleTreasureEntered;//イベントを購読。イベントが発火されたら以下のHandleを実行
        player.OnTreasureExited += HandleTreasureExited;
        Debug.Log("購読しています");
        if (treasureSprites.Length > 0)
        {
            treasureNum = Random.Range(0, treasureSprites.Length);//intの時は最大値は含まれない（(0,1)なら必ず0を返す）
            if (treasureSprites[treasureNum] != null)
            {
                treasureImage.sprite = treasureSprites[treasureNum];
            }
            else
            {
                Debug.LogError("treasureSpritesのElement" + treasureNum + "がNoneです");
            }
        }
        else
        {
            Debug.LogError("treasureSpritesがList is emptyになっています");
        }
        treasureEffect = Instantiate(treasureVFX, transform.position, Quaternion.identity);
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
    void OnDestroy()
    {
        Destroy(treasureEffect);
    }
}
