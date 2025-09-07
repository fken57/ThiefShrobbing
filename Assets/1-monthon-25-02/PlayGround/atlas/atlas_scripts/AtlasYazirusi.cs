using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AtlasYazirusi : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI yazirusiText;
    [SerializeField] AudioClip selectSound;
    InputAction walkAction;

    public int difficulty { get; private set; } = 1;

    //difficultyはここで設定するのではなくて他のスクリプトにある数値を
    //持ってくることになるかも？
    private AtlasSettingUI atlasSettingUI;
    [SerializeField] GameObject atlasSettingUIObject;

    void Awake()
    {
        // transform.position の代わりに rectTransform.anchoredPosition を使用
        yazirusiText.rectTransform.anchoredPosition = new Vector2(1000, 725 - (difficulty - 1) * 150);
        walkAction = InputSystem.actions["Move"];
        atlasSettingUI = atlasSettingUIObject.GetComponent<AtlasSettingUI>();
    }

    void Update()
    {
        //上下で難易度を変える、矢印のいちも変数によって変わる
        if (walkAction.WasPressedThisFrame())
        {
            if (atlasSettingUI.escapeCount == false)
            {
                var y = walkAction.ReadValue<Vector2>().y;
                if (y > 0 && difficulty > 1)
                {
                    difficulty--;
                    // transform.position の代わりに rectTransform.anchoredPosition を使用
                    yazirusiText.rectTransform.anchoredPosition = new Vector2(1000, 725 - (difficulty - 1) * 150);
                }
                else if (y < 0 && difficulty < 4)
                {
                    difficulty++;
                    // transform.position の代わりに rectTransform.anchoredPosition を使用
                    yazirusiText.rectTransform.anchoredPosition = new Vector2(1000, 725 - (difficulty - 1) * 150);
                }
            }
        }

        //エンターキーで決定
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (atlasSettingUI.escapeCount == false)
            {
                TitleDifficulty.Instance.SetTitleDifficulty(difficulty);
                SceneManager.LoadScene("Game");
                AudioSource.PlayClipAtPoint(selectSound, Camera.main.transform.position);
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("atlas_explanation");
        }
    }
}