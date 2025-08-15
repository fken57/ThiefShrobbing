using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class EscUIManager : MonoBehaviour
{
    
    [SerializeField] Button BackButton;
    [SerializeField] Button EscapeButton;
    [SerializeField] GameObject Thisobject;

    

    public static EscUIManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("EscUIManagerが複数存在します");
            return;
        }
    }

    void Start()
    {
        // ボタンのonClickイベントにリスナーを追加
        BackButton.onClick.AddListener(BackOnClick);
        EscapeButton.onClick.AddListener(EscapeOnClick);
    }

    // ゲームオブジェクトをアクティブにするメソッド
    void BackOnClick()
    {
        Thisobject.SetActive(false);
    }

    void EscapeOnClick()
    {
        Thisobject.SetActive(false);
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
    void Update()
    {
        // Escキーが押されたかどうかを毎フレームチェック
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnityEditor.EditorApplication.isPlaying = false;
            Application.Quit();
        }
    }
}
