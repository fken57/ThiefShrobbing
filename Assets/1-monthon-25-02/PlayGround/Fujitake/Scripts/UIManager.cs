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
    [SerializeField] private String GameScene;
    [SerializeField] private GameObject pauseMenuUI;  // ポーズメニューのUIパネル
    [SerializeField] private Button resumeButton;     // 再開ボタン
    [SerializeField] private Button quitButton;       // 終了ボタン

    public static UIManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("EscManagerが複数存在します");
            return;
        }
        Player = GameObject.FindGameObjectWithTag("Player");
    }


    private bool isPaused = false;

    private void Start()
    {
        // パネルを初期状態で非表示に
        pauseMenuUI.SetActive(false);
        GameOverUI.SetActive(false); // ゲームオーバーUIを非表示にする
        // ボタンのonClickイベントにリスナーを追加
        RetryButton.onClick.AddListener(RetryOnClick);
        ExitButton.onClick.AddListener(ExitOnClick);

        // ボタンにリスナーを追加
        resumeButton.onClick.AddListener(ResumeGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void Update()
    {
        // ESCキーでポーズ切り替え
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }

        // ゲームオーバー状態のチェック
        if (Player == null)
        {
            GameOverUI.SetActive(true); // ゲームオーバーUIを表示
            pauseMenuUI.SetActive(false); // ポーズメニューを非表示にする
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
        // ゲーム時間を停止
        Time.timeScale = 0f;

        // UIを表示
        pauseMenuUI.SetActive(true);

        // ポーズ状態を更新
        isPaused = true;
    }

    public void ResumeGame()
    {
        // ゲーム時間を通常に戻す
        Time.timeScale = 1f;

        // UIを非表示
        pauseMenuUI.SetActive(false);

        // ポーズ状態を更新
        isPaused = false;
    }

    public void QuitGame()
    {
        // ゲーム時間を元に戻す
        Time.timeScale = 1f;

        // アプリケーション終了（エディタでは動作しない）
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
    void RetryOnClick()
    {
        GameOverUI.SetActive(false);
        SceneManager.LoadScene(GameScene);
        Time.timeScale = 1; // ゲームの時間を再開
    }
    void ExitOnClick()
    {
        GameOverUI.SetActive(false);
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }
}
