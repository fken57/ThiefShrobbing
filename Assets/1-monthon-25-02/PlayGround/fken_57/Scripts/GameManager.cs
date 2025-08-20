using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;
    public static GameManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
        {
            Debug.Log("ゲームオーバー状態です。");
            Time.timeScale = 0; // ゲームを停止;
            //ここにゲームオーバーの処理を記述したい。
        }
    }
}
