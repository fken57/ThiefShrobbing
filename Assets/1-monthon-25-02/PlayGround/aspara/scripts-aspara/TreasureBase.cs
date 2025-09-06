using UnityEngine;
using UnityEngine.UI;

public class TreasureBase : MonoBehaviour
{
    [SerializeField] float openingTime;
    [SerializeField] int value;
    [SerializeField] GameObject treasureUI;
    private PlayerXController player;
    [SerializeField] Sprite[] vegetableSprites;
    [SerializeField] Sprite[] otherSprites;
    [SerializeField] Sprite[] fleshSprites;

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
    public void SetVegetable()
    {
        if (vegetableSprites.Length > 0)
        {
            treasureNum = Random.Range(0, vegetableSprites.Length);//intの時は最大値は含まれない（(0,1)なら必ず0を返す）
            if (vegetableSprites[treasureNum] != null)
            {
                treasureImage.sprite = vegetableSprites[treasureNum];
            }
            else
            {
                Debug.LogError("vegetableSpritesのElement" + treasureNum + "がNoneです");
            }
        }
        else
        {
            Debug.LogError("vegetableSpritesがList is emptyになっています");
        }
    }
    public void SetOther()
    {
        if (otherSprites.Length > 0)
        {
            treasureNum = Random.Range(0, otherSprites.Length);//intの時は最大値は含まれない（(0,1)なら必ず0を返す）
            if (otherSprites[treasureNum] != null)
            {
                treasureImage.sprite = otherSprites[treasureNum];
            }
            else
            {
                Debug.LogError("otherSpritesのElement" + treasureNum + "がNoneです");
            }
        }
        else
        {
            Debug.LogError("otherSpritesがList is emptyになっています");
        }
    }
    public void SetFlesh()
    {
        if (fleshSprites.Length > 0)
        {
            treasureNum = Random.Range(0, fleshSprites.Length);//intの時は最大値は含まれない（(0,1)なら必ず0を返す）
            if (fleshSprites[treasureNum] != null)
            {
                treasureImage.sprite = fleshSprites[treasureNum];
            }
            else
            {
                Debug.LogError("fleshSpritesのElement" + treasureNum + "がNoneです");
            }
        }
        else
        {
            Debug.LogError("fleshSpritesがList is emptyになっています");
        }
    }
}
