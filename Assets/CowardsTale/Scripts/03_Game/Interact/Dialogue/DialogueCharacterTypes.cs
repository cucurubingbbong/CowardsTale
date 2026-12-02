using UnityEngine;

/// <summary>
/// 캐릭터가 표시되는 위치
/// </summary>
public enum DialogueCharacterPosition
{
    Center = 0,
    Left = 1,
    Right = 2
}

/// <summary>
/// 캐릭터에게 적용할 행동 유형
/// </summary>
public enum DialogueCharacterAction
{
    Show,
    Hide
}

/// <summary>
/// 캐릭터에게 적용할 연출 유형
/// </summary>
public enum DialogueCharacterEffect
{
    None,
    Shake,
    Jump
}

/// <summary>
/// 대사에 함께 등장하는 캐릭터의 연출 데이터
/// </summary>
[System.Serializable]
public struct DialogueCharacterCommand
{
    /// <summary>
    /// 캐릭터에게 적용할 행동 유형
    /// </summary>
    public DialogueCharacterAction action;

    /// <summary>
    /// 캐릭터가 표시되는 위치
    /// </summary>
    public DialogueCharacterPosition position;

    /// <summary>
    /// 등장할 캐릭터 데이터
    /// </summary>
    public CharacterData characterData;

    /// <summary>
    /// 캐릭터의 감정 유형
    /// </summary>
    public EmotionType emotionType;
}