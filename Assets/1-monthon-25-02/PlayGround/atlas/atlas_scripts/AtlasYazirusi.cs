using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AtlasYazirusi : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI yazirusiText;
    InputAction walkAction;
    [SerializeField] int difficulty;
    //difficultyはここで設定するのではなくて他のスクリプトにある数値を
    //持ってくることになるかも？
    private AtlasSettingUI atlasSettingUI;
    [SerializeField] GameObject atlasSettingUIObject;

    void Awake()
    {
        yazirusiText.transform.position = new Vector3(880, 1220 - difficulty * 300, 0);
        walkAction = InputSystem.actions["Move"];
        atlasSettingUI = atlasSettingUIObject.GetComponent<AtlasSettingUI>();
    }
    
    void Update()
    {
        //上下で難易度を変える、矢印のいちも変数によって変わる
        if (walkAction.WasPressedThisFrame())
        {
            var y = walkAction.ReadValue<Vector2>().y;
            if (y > 0 && difficulty > 1)
            {
                difficulty--;
                yazirusiText.transform.position = new Vector3(880, 1220 - difficulty * 300, 0);
            }
            else if (y < 0 && difficulty < 3)
            {
                difficulty++;
                yazirusiText.transform.position = new Vector3(880, 1220 - difficulty * 300, 0);
            }
        }
        //エンターキーで決定
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (atlasSettingUI.escapeCount == false)
            {
                SceneManager.LoadScene("Game");
            }
        }
    }
}