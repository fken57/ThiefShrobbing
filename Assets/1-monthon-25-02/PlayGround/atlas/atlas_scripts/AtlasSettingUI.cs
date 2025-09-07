using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AtlasSettingUI : MonoBehaviour
{
    public bool escapeCount;
    [SerializeField] private GameObject settingUI1;
    [SerializeField] private GameObject settingUI2;
    [SerializeField] private GameObject settingUI3;
    [SerializeField] private GameObject settingUI4;
    [SerializeField] private GameObject settingUI5;
    [SerializeField] private GameObject settingUI6;
    [SerializeField] private GameObject settingUI7; 
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        escapeCount = false;
        settingUI1.SetActive(escapeCount);
        settingUI2.SetActive(escapeCount);
        settingUI3.SetActive(escapeCount);
        settingUI4.SetActive(escapeCount);
        settingUI5.SetActive(escapeCount);
        settingUI6.SetActive(escapeCount);
        bgmSlider.onValueChanged.AddListener(OnBgmVolumeChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            escapeCount = !escapeCount;
            settingUI1.SetActive(escapeCount);
            settingUI2.SetActive(escapeCount);
            settingUI3.SetActive(escapeCount);
            settingUI4.SetActive(escapeCount);
            settingUI5.SetActive(escapeCount);
            settingUI6.SetActive(escapeCount);
        }
    }

    void OnBgmVolumeChanged(float volume)
    {
        AudioManager.Instance.BgmVolume = volume;
    }

    void OnSfxVolumeChanged(float volume)
    {
        AudioManager.Instance.SfxVolume = volume;
    }
}