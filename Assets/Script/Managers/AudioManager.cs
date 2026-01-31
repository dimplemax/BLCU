using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 音效管理 - 背景音乐、交互音效
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("音效资源")]
    public AudioClip bgm; // 古风背景音乐
    public AudioClip snapSuccess; // 吸附成功音效
    public AudioClip taskComplete; // 任务完成音效
    public AudioClip interactSound; // 点击交互音效

    private AudioSource bgmSource;
    private AudioSource soundSource;
    private Dictionary<string, AudioClip> soundDict = new Dictionary<string, AudioClip>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // 添加音频源
        bgmSource = gameObject.AddComponent<AudioSource>();
        soundSource = gameObject.AddComponent<AudioSource>();

        // 初始化音效字典
        soundDict.Add("SnapSuccess", snapSuccess);
        soundDict.Add("TaskComplete", taskComplete);
        soundDict.Add("Interact", interactSound);

        // 播放背景音乐
        PlayBGM();
    }

    /// <summary>
    /// 播放背景音乐
    /// </summary>
    public void PlayBGM()
    {
        bgmSource.clip = bgm;
        bgmSource.loop = true;
        bgmSource.volume = 0.3f;
        bgmSource.Play();
    }

    /// <summary>
    /// 播放音效
    /// </summary>
    public void PlaySound(string soundName)
    {
        if (soundDict.ContainsKey(soundName))
        {
            soundSource.PlayOneShot(soundDict[soundName]);
        }
    }
}

