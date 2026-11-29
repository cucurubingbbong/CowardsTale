using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 오디오 라이브러리
/// </summary>
[CreateAssetMenu(fileName = "NewAudioLibrary", menuName = "Core/Audio", order = 1)]
public class AudioLibrary
{
    [SerializeField] private List<AudioEntry> clips = new();

    private Dictionary<string , AudioClip> clipMap;

    public AudioClip GetClip(string id)
    {
        if(clipMap == null) BuildMap();

        if(clipMap.TryGetValue(id , out AudioClip clip)) return clip;

        Debug.LogWarning($"찾을수 없는 오디오 Id {id}");
        return null;
    }

    private void BuildMap()
    {
        clipMap = new Dictionary<string, AudioClip>();

        foreach (AudioEntry entry in clips)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Id) || entry.Clip == null) continue;

            if (clipMap.ContainsKey(entry.Id))
            {
                Debug.LogWarning($"중복된 오디오 {entry.Id}");
                continue;
            }
        }
    }
}

/// <summary>
/// 오디오 엔트리
/// </summary>
[Serializable]
public class AudioEntry
{
    /// <summary>
    /// 오디오의 ID
    /// </summary>
    public string Id;

    /// <summary>
    /// 재생될 오디오클립
    /// </summary>
    public AudioClip Clip;
}
