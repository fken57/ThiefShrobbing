using System;
using UnityEngine;

public class AtlasAudio : MonoBehaviour
{
    [SerializeField] AudioClip bgmClip;

    void Awake()
    {
        AudioManager.Instance.PlayBgm(bgmClip);
    }
}
