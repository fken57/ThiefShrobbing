using System;
using UnityEngine;

public class AtlasAudio : MonoBehaviour
{
    [SerializeField] AudioClip bgmClip;
    [SerializeField] AudioClip SEtest;

    void Awake()
    {
        AudioManager.Instance.PlayBgm(bgmClip);
        AudioManager.Instance.PlaySfx(SEtest);
    }
}
