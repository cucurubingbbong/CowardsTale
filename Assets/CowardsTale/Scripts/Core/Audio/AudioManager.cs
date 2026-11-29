using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
    [Header("오디오 라이브러리")]
    [SerializeField] private AudioLibrary audioLibrary;


    [Header("오디오 소스")]
    [SerializeField] private AudioSource m_bgmSource = null;
    [SerializeField] private AudioSource m_sfxSource = null;

    [Header("Volume")]
    [Range(0f, 1f)]
    // 마스터 볼륨
    [SerializeField] private float m_masterVolume = 1.0f;

    [Range(0f, 1f)]
    // Bgm 볼륨
    [SerializeField] private float m_bgmVolume = 1.0f;

    [Range(0f, 1f)]
    // Sfx 볼륨
    [SerializeField] private float m_sfxVolume = 1.0f;

    public void PlayBgm(string id , bool restart = false)
    {
        AudioClip clip = audioLibrary.GetClip(id);

        if(clip == null) return;

        if(!restart && m_bgmSource.clip == clip && m_bgmSource.isPlaying) return;

        m_bgmSource.clip = clip;
        m_bgmSource.Play();
    }

    public void StopBGM()
    {
        m_bgmSource.Stop();
        m_bgmSource.clip = null;
    }
}
