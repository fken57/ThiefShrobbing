using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] Button restartButton;
    [SerializeField] Button titleButton;
    [SerializeField] TMP_Text gameResultText;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] GameObject bonusText;
    // Start is called 
    // once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    public void Start()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(() =>
            {
                GameManager.Instance.RestartGame();
            });
        }
        if (titleButton != null)
        {
            titleButton.onClick.AddListener(() =>
            {
                GameManager.Instance.QuitGame();
            });
        }
    }

    public void SetGameResultText(string result)
    {
        if (gameResultText != null)
        {
            gameResultText.text = result;
        }
    }

    public void SetScoreText(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    public void BonusText()
    {
        bonusText.SetActive(true);
    }
}
