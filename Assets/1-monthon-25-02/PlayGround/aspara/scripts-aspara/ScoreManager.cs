using Unity.VisualScripting;
#if UNITY_EDITOR
using UnityEditor.Rendering.LookDev;
#endif
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public int sumScore;
    [SerializeField] float goalBonus;//ゴール時のスコア乗算倍率
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("ScoreManagerが複数存在します");
            return;
        }
    }
    void Start()
    {
        sumScore = 0;
    }
    void Update()
    {

    }
    public void AddScore(int treasureScore)
    {
        sumScore += treasureScore;
        Debug.Log("スコア：" + sumScore + "(+" + treasureScore + ")");
    }
    public void MultiplyScore()
    {
        //もしスコアが小数になっても切り捨てる。
        sumScore = Mathf.FloorToInt(sumScore * goalBonus);
        Debug.Log("最終スコア：" + sumScore);
    }
}
