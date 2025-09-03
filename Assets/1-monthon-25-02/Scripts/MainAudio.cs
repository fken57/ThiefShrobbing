using UnityEngine;

public class MainAudio : MonoBehaviour
{
    [SerializeField] AudioClip bgmClip;

    void Awake()
    {
        AudioManager.Instance.PlayBgm(bgmClip);
    }
}

