using UnityEngine;
using TMPro;

public class DifficultyManager : MonoBehaviour
{
    // Singletonインスタンス
    public static DifficultyManager Instance { get; private set; }

    [SerializeField] int initialDifficulty = 1;
    public int currentDifficulty { get; private set; }
    [SerializeField] int maxDifficulty = 10;
    [SerializeField] ScoreManager scoreManager;
    private float currentTime = 0f;
    [SerializeField] int ScoreInterval = 3000;
    [SerializeField] float difficultyIncreaseInterval = 30f;

    void Awake()
    {
        // Singletonインスタンスの設定
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentDifficulty = initialDifficulty; // 初期難易度の設定
        }
        else
        {
            // 既にインスタンスが存在する場合、重複するオブジェクトを破棄
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // currentDifficultyがAwakeで設定されるため、Startは空でもOK
    }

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
        if (scoreManager != null && scoreManager.sumScore >= currentDifficulty * ScoreInterval)
        {
            currentDifficulty++;
            Debug.Log("難易度が" + currentDifficulty + "になりました。");
        }
    }
}