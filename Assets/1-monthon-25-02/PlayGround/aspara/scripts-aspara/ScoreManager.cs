using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    public int sumScore;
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
    }
}
