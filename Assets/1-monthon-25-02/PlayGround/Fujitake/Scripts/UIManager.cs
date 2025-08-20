using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject Player;
    [SerializeField] private Button RetryButton;
    [SerializeField] private Button ExitButton;
    [SerializeField] private GameObject GameOverUI;
    [SerializeField] private string GameScene;
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitButton;

    public static UIManager Instance { get; private set; }

    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // シーンをまたいで存在させる場合はこちらを使用
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogError("UIManagerが複数存在します。");
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        pauseMenuUI.SetActive(false);
        GameOverUI.SetActive(false);

        RetryButton.onClick.AddListener(RetryOnClick);
        ExitButton.onClick.AddListener(ExitOnClick);
        resumeButton.onClick.AddListener(ResumeGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void Update()
    {
        // ゲームオーバー状態のチェック
        if (GameManager.Instance.isGameOver)
        {
            // ゲームオーバー時にポーズメニューが表示されないようにする
            if (pauseMenuUI.activeSelf)
            {
                pauseMenuUI.SetActive(false);
            }

            // ゲームオーバーUIを表示し、時間を停止
            if (!GameOverUI.activeSelf)
            {
                GameOverUI.SetActive(true);
                Time.timeScale = 0;
            }
            return;
        }

        // ESCキーでポーズ切り替え
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        // ポーズ状態に応じて時間を制御
        if (isPaused)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        isPaused = false;
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    
    // ゲームオーバー時にプレイヤーが呼び出すメソッド
    public void ShowGameOverUI()
    {
        // GameManagerのisGameOverをtrueにする
        GameManager.Instance.isGameOver = true;
    }

    void RetryOnClick()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(GameScene);
    }

    void ExitOnClick()
    {
        Time.timeScale = 1;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}