
using UnityEngine;

[System.Serializable]
public struct DialogueData
{
    /// <summary>
    /// 대사 텍스트
    /// </summary>
    [TextArea(1, 5)]
    public string dialogueText;

    /// <summary>
    /// 대사에 해당하는 캐릭터 데이터
    /// </summary>
    public CharacterData characterData;

    /// <summary>
    /// 대사에 해당하는 배경 이미지
    /// </summary>
    public Sprite backgroundImage;

    /// <summary>
    /// 대사에 해당하는 캐릭터의 감정 유형
    /// </summary>
    public EmotionType emotionType;

    // ==================== 연출 관련 데이터 ====================

    /// <summary>
    /// 현재 대사를 말하는 캐릭터의 위치
    /// </summary>
    public DialogueCharacterPosition speakerPosition;

    /// <summary>
    /// 현재 대사를 말하는 캐릭터에게 적용할 연출
    /// </summary>
    public DialogueCharacterEffect speakerEffect;

    /// <summary>
    /// 현재 대사 시작 시 모든 캐릭터를 초기화할지 여부
    /// </summary>
    public bool clearCharacters;

    /// <summary>
    /// 현재 대사에서 함께 처리할 캐릭터 연출 배열
    /// </summary>
    public DialogueCharacterCommand[] characterCommands;
}
