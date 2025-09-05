using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class AtlasTitleScript : MonoBehaviour
{
    [SerializeField] AudioClip TitleBgmClip;
    

    void Awake()
    {
        AudioManager.Instance.PlayBgm(TitleBgmClip);
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SceneManager.LoadScene("atlas_choosing");
        }
    }
}