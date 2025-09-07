using UnityEngine;
public class TitleDifficulty : MonoBehaviour
{
    private int titleDifficulty;
    public static TitleDifficulty Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        titleDifficulty = 3;
        DontDestroyOnLoad(this.gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame

    public int GetTitleDifficulty()
    {
        return titleDifficulty;
    }

    public void SetTitleDifficulty(int difficulty)
    {
        titleDifficulty = difficulty;
        Debug.Log("難易度" + titleDifficulty);
    }

}
