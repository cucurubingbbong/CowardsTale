using UnityEngine;
using UnityEngine.UIElements;

[System.Serializable]
public struct CharImgData
{
    /// <summary>
    /// 감정 유형
    /// </summary>
    public EmotionType emotionType;

    /// <summary>
    /// 캐릭터 이미지
    /// </summary>
    public Sprite charImg;
}