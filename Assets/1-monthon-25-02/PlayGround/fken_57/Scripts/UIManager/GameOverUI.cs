using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] Button restartButton;
    [SerializeField] Button titleButton;
    // Start is called 
    // once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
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
}
