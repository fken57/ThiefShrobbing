using UnityEngine;
using System.Collections.Generic;

public class TreasureSpawnManager : MonoBehaviour
{
    private List<TreasureSpawnPoint> spawnPoints;
    private List<TreasureSpawnPoint> treasurePoints;
    [SerializeField] GameObject commonTreasure;
    [SerializeField] GameObject unCommonTreasure;
    [SerializeField] GameObject rareTreasure;
    private PlayerXController pxc;
    [SerializeField] int maxTreasureCount;
    private TreasureSpawnPoint treasurePoint;
    [SerializeField] float waitTime;
    private float coolTime;

    void Start()
    {
        pxc = FindFirstObjectByType<PlayerXController>();
        spawnPoints = new List<TreasureSpawnPoint>(FindObjectsOfType<TreasureSpawnPoint>());
        treasurePoints = new List<TreasureSpawnPoint>();
        for (var i = 0; i < maxTreasureCount; i++)
        {
            int randomInt = Random.Range(0, spawnPoints.Count);
            if (spawnPoints[randomInt].type == TreasureType.Common)
            {
                Instantiate(commonTreasure, spawnPoints[randomInt].transform.position, Quaternion.identity);
                //リストから外し、新たなリストに追加
                treasurePoints.Add(spawnPoints[randomInt]);
                spawnPoints.Remove(spawnPoints[randomInt]);
                pxc.currentTreasureCount += 1;
            }
            else if (spawnPoints[randomInt].type == TreasureType.UnCommon)
            {
                Instantiate(unCommonTreasure, spawnPoints[randomInt].transform.position, Quaternion.identity);
                //リストから外し、新たなリストに追加
                treasurePoints.Add(spawnPoints[randomInt]);
                spawnPoints.Remove(spawnPoints[randomInt]);
                pxc.currentTreasureCount += 1;
            }
            else if (spawnPoints[randomInt].type == TreasureType.Rare)
            {
                Instantiate(rareTreasure, spawnPoints[randomInt].transform.position, Quaternion.identity);
                //リストから外し、新たなリストに追加
                treasurePoints.Add(spawnPoints[randomInt]);
                spawnPoints.Remove(spawnPoints[randomInt]);
                pxc.currentTreasureCount += 1;
            }
        }
    }
    void Update()
    {
        coolTime = Mathf.MoveTowards(coolTime, 0, Time.deltaTime);
        bool isCondition = pxc.currentTreasureCount < pxc.lastTreasureCount;
        if (isCondition)//もし宝が盗られたらそのフレームだけ
        {
            Debug.Log("宝が盗られた");
            foreach (var tp in treasurePoints)
            {
                if (tp.transform.position == pxc.CurrentTreasurePos)//盗った宝の座標が今出ている宝のリストの要素の座標に一致していたら
                {
                    spawnPoints.Add(tp);//その宝をspawnのリストに戻して
                    treasurePoint = tp;//ここでtp消せないので一旦値を格納して
                }
            }
            if (treasurePoint == null)//LegendTreasureのケア
            {
                Debug.Log("Legend取得");
            }
            else
            {
                treasurePoints.Remove(treasurePoint);//ここで今出ている宝リストから消す
            }
        }
        if (coolTime == 0)//waitTime秒に一回動く
        {
            if (pxc.currentTreasureCount < maxTreasureCount)
            {
                //宝のスポーン処理
                int randomInt = Random.Range(0, spawnPoints.Count);
                if (spawnPoints[randomInt].type == TreasureType.Common)
                {
                    Instantiate(commonTreasure, spawnPoints[randomInt].transform.position, Quaternion.identity);
                    //リストから外し、新たなリストに追加
                    treasurePoints.Add(spawnPoints[randomInt]);
                    spawnPoints.Remove(spawnPoints[randomInt]);
                    pxc.currentTreasureCount += 1;
                }
                else if (spawnPoints[randomInt].type == TreasureType.UnCommon)
                {
                    Instantiate(unCommonTreasure, spawnPoints[randomInt].transform.position, Quaternion.identity);
                    //リストから外し、新たなリストに追加
                    treasurePoints.Add(spawnPoints[randomInt]);
                    spawnPoints.Remove(spawnPoints[randomInt]);
                    pxc.currentTreasureCount += 1;
                }
                else if (spawnPoints[randomInt].type == TreasureType.Rare)
                {
                    Instantiate(rareTreasure, spawnPoints[randomInt].transform.position, Quaternion.identity);
                    //リストから外し、新たなリストに追加
                    treasurePoints.Add(spawnPoints[randomInt]);
                    spawnPoints.Remove(spawnPoints[randomInt]);
                    pxc.currentTreasureCount += 1;
                }
            }
            coolTime = waitTime;
        }
        pxc.lastTreasureCount = pxc.currentTreasureCount;//時間があれば絶対にこの二つをここで管理する方式に切り替える！
    }
}
