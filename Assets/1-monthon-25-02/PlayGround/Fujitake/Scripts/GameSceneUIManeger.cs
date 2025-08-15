using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameSceneUIManager : MonoBehaviour
{
    [SerializeField] private string EscUIScene; // シーンの名前で指定
    public static GameSceneUIManager Instance { get; private set; }

    void Awake() 
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("GameSceneUIManagerが複数存在します");
            return;
        }
    }

    void Update()
    {
        // Escキーが押されたかどうかを毎フレームチェック
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Escキーが押されたら、EscUIManagerクラスを呼び出す
            var escUIManager = EscUIManager.Instance;
            //シーンを呼び出す
            SceneManager.LoadScene(EscUIScene);
        }
    }
}
