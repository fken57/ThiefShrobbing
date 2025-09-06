using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EscUI : MonoBehaviour
{
    [SerializeField] Button resumeButton;
    [SerializeField] Button titleButton;
    [SerializeField] Button controlButton;
    [SerializeField] GameObject howToControl;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    public void Start()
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
        if (controlButton != null)
        {
            controlButton.onClick.AddListener(() =>
            {
                howToControl.SetActive(true);
                this.gameObject.SetActive(false);
            });


        }
    }
}
