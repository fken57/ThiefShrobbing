using UnityEngine;
using UnityEngine.UI;

public class EscUI : MonoBehaviour
{
    [SerializeField] Button resumeButton;
    [SerializeField] Button titleButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(() =>
            {
                // ポーズ解除の処理をここに追加
                GameManager.Instance.TogglePause();
            });
        }
        if (titleButton != null)
        {
            titleButton.onClick.AddListener(() =>
            {
                // タイトルに戻る処理をここに追加
                GameManager.Instance.QuitGame();
            });
        }
    }
}
