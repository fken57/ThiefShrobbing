using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject playCanvas;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private Volume globalVolume;
    public static MenuManager Instance { get; private set; }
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

    // Start関数は必要に応じて使用
    private void Start()
    {
        // 念のためnullチェック
        if (globalVolume == null)
        {
            Debug.LogError("Global Volume is not assigned in the Inspector.");
        }
        OnPauseStateChanged();
    }

    public void OnPauseStateChanged()
    {
        if (GameManager.Instance.isPaused|| GameManager.Instance.isGameOver)
        {
            // globalVolumeのGameObjectを有効化
            globalVolume.gameObject.SetActive(true);
            Debug.Log("Menu Opened");
        }
        else
        {
            globalVolume.gameObject.SetActive(false);

            Debug.Log("Menu Closed");
        }
    }
}