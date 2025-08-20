using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance{get; private set;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        var obj = new GameObject("AudioManager");
        DontDestroyOnLoad(obj);
        Instance = obj.AddComponent<AudioManager>();
    }
    AudioSource bgmAudioSource;
    AudioSource sfxAudioSource;
    void Awake()
    {
        bgmAudioSource = gameObject.AddComponent<AudioSource>();
        sfxAudioSource = gameObject.AddComponent<AudioSource>();

        // BGM はループするようにする
        bgmAudioSource.loop = true;
    }
    // BGMをループ再生する
    public void PlayBgm(AudioClip clip)
    {
        bgmAudioSource.clip = clip;
        bgmAudioSource.Play();
    }

    //BGMを停止する
    public void StopBgm()
    {
        bgmAudioSource.Stop();
    }

    // 効果音を再生する
    public void PlaySfx(AudioClip clip)
    {
        sfxAudioSource.PlayOneShot(clip);
    }
}
