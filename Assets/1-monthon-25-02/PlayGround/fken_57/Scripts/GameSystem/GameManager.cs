using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;
    public static GameManager Instance { get; private set; }
    public bool isPaused = false;
    public bool isPlayerWin = false; // プレイヤーが勝利したかどうかのフラグ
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
        Time.timeScale = 1; // ゲームを再開
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver)
        {
            TogglePause();
        }
        
    }

    public void GameOver()
    {
        Time.timeScale = 0; // ゲームを停止
        isGameOver = true;
        MenuManager.Instance.OnPauseStateChanged();
        GameUIManager.Instance.GameOverUIHandler();
    }

    public void PlayerWin()
    {
        isPlayerWin = true;
        isGameOver = true;
        Time.timeScale = 0; // ゲームを停止
        MenuManager.Instance.OnPauseStateChanged();
        GameUIManager.Instance.GameOverUIHandler();
    }

    public void RestartGame()
    {
        Time.timeScale = 1; // ゲームを再開
        isGameOver = false;
        // シーンのリロードなど、ゲームの再スタート処理をここに追加
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0; // ゲームを停止
            MenuManager.Instance.OnPauseStateChanged();
            GameUIManager.Instance.EscUIHandler();
        }
        else
        {
            Time.timeScale = 1; // ゲームを再開
            MenuManager.Instance.OnPauseStateChanged();
            GameUIManager.Instance.EscUIHandler();
        }
    }
}
