using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] int initialDifficulty = 1;
    public int currentDifficulty { get; private set;}
    [SerializeField] int maxDifficulty = 10;
    [SerializeField] ScoreManager scoreManager;
    private float currentTime = 0f;
    [SerializeField] int ScoreInterval = 3000;// スコアが上がる間隔
    [SerializeField] float difficultyIncreaseInterval = 30f; // 難易度が上がる間隔（秒）
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= difficultyIncreaseInterval)
        {
            currentTime = 0f;
            if (currentDifficulty < maxDifficulty)
            {
                currentDifficulty++;
                Debug.Log("難易度が" + currentDifficulty + "になりました。");
            }
        }
        if(scoreManager.sumScore >= currentDifficulty * ScoreInterval)
        {
            currentDifficulty++;
            Debug.Log("難易度が" + currentDifficulty + "になりました。");
        }
    }
}
