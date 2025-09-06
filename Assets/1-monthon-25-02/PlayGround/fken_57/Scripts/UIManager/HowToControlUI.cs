using UnityEngine;
using UnityEngine.UI;

public class HowToControlUI : MonoBehaviour
{
    [SerializeField] GameObject EscUI;
    [SerializeField] Button exitButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(() =>
            {
                // ポーズ解除の処理をここに追加
                EscUI.SetActive(true);
                this.gameObject.SetActive(false);
            });
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
