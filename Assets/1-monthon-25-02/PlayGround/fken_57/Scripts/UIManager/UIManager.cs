using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] GameOverUI gameOverUI;
    [SerializeField] MenuManager menuManager;
    [SerializeField] EscUI escUI;
    public static GameUIManager Instance { get; private set; }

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
    void Start()
    {
        EscUIHandler();
        GameOverUIHandler();
    }

    public void EscUIHandler()
    {
        if (GameManager.Instance.isPaused && !GameManager.Instance.isGameOver)
        {
            escUI.gameObject.SetActive(true);
        }
        else
        {
            escUI.gameObject.SetActive(false);
        }
    }

    public void GameOverUIHandler()
    {
        if (GameManager.Instance.isGameOver)
        {
            gameOverUI.gameObject.SetActive(true);
            gameOverUI.SetGameResultText(GameManager.Instance.isPlayerWin ? "You Win!" : "Dead");
            gameOverUI.SetScoreText(ScoreManager.Instance.sumScore);
            if(GameManager.Instance.isPlayerWin)
            {
                StartCoroutine(StopForBonusText());
            }
        }
        else
        {
            gameOverUI.gameObject.SetActive(false);
        }
    }

    IEnumerator StopForBonusText()
    {
        float timer = 0f;
        float waitTime = 2f;
        while (timer < waitTime)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        gameOverUI.BonusText();
    }
}
