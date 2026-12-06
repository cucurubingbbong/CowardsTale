using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Dialogue/CharacterData")]
public class CharacterData : ScriptableObject
{
    /// <summary>
    /// 캐릭터의 이름
    /// </summary>
    public string characterName;

    /// <summary>
    /// 캐릭터의 유형
    /// </summary>
    public CharacterType characterType;

    /// <summary>
    /// 캐릭터의 감정 유형과 이미지 데이터 배열
    /// </summary>
    public CharImgData[] charImgDataArray;
    private Dictionary<EmotionType, Sprite> charImgDictionary;

    /// <summary>
    /// 캐릭터 데이터가 매핑 되어있는지
    /// </summary>
    public bool IsInit { get; private set; } = false;

    public void Init()
    {
        if (IsInit) return;

        charImgDictionary = new Dictionary<EmotionType, Sprite>();

        if (charImgDataArray != null)
        {
            foreach (CharImgData entry in charImgDataArray) charImgDictionary[entry.emotionType] = entry.charImg;
        }

        IsInit = true;
    }

    /// <summary>
    /// 감정 유형에 따른 캐릭터 이미지를 반환하는 메서드
    /// </summary>
    /// <param name="emotionType">감정 유형</param>
    /// <returns></returns>

    public Sprite GetCharImg(EmotionType emotionType)
    {
        // ?은 null 병합 연산자로, charImgDictionary에서 emotionType에 해당하는 Sprite를 가져오고, 없으면 null을 반환합니다.
        // 여기서 첨배웟네요 2026.4.20
        Init();
        return charImgDictionary.TryGetValue(emotionType, out Sprite charImg) ? charImg : null;
    }
}
