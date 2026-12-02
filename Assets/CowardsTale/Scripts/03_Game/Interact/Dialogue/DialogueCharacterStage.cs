
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 대화에 등장하는 캐릭터의 위치 및 연출을 관리하는 클래스
/// </summary>
public class DialogueCharacterStage : MonoBehaviour
{
    [Header("캐릭터 위치 설정")]
    [SerializeField] private Image m_leftImage;
    [SerializeField] private Image m_centerImage;
    [SerializeField] private Image m_rightImage;

    [Header("캐릭터 강조 설정")]
    [SerializeField, Range(0f, 1f)]
    private float m_nonSpeakerBrightness = 0.55f;

    [SerializeField, Range(1f, 1.2f)]
    private float m_speakerScale = 1.06f;

    [Header("캐릭터 연출 설정")]
    [SerializeField, Min(0.01f)]
    private float m_transitionDuration = 0.25f;

    [SerializeField, Min(0.01f)]
    private float m_effectDuration = 0.35f;

    [SerializeField, Min(0f)]
    private float m_shakeDistance = 12f;

    [SerializeField, Min(0f)]
    private float m_jumpDistance = 25f;

    // 캐릭터 슬롯 배열
    private CharacterSlot[] m_slots;

    /// <summary>
    /// 캐릭터 슬롯의 현재 상태를 관리하는 클래스
    /// </summary>
    private sealed class CharacterSlot
    {
        // 캐릭터 이미지
        public readonly Image m_image;

        // 캐릭터의 최초 위치
        public readonly Vector2 m_originPosition;

        // 캐릭터의 최초 크기
        public readonly Vector3 m_originScale;

        // 캐릭터의 최초 색상
        public readonly Color m_originColor;

        // 현재 슬롯에 표시되는 캐릭터 데이터
        public CharacterData m_characterData;

        // 현재 캐릭터가 표시되는 상태인지 여부
        public bool m_isVisible;

        // 현재 대사를 말하는 캐릭터인지 여부
        public bool m_isSpeaker;

        // 현재 캐릭터의 투명도
        public float m_alpha;

        // 현재 캐릭터의 강조 정도
        public float m_focus;

        // 현재 적용 중인 연출 유형
        public DialogueCharacterEffect m_effect;

        // 현재 연출의 진행 시간
        public float m_effectTime;

        /// <summary>
        /// 캐릭터 슬롯의 초기 데이터를 설정합니다.
        /// </summary>
        /// <param name="argImage">슬롯에 사용되는 캐릭터 이미지</param>
        public CharacterSlot(Image argImage)
        {
            m_image = argImage;
            m_originPosition = argImage.rectTransform.anchoredPosition;
            m_originScale = argImage.rectTransform.localScale;
            m_originColor = argImage.color;
        }
    }

    /// <summary>
    /// 캐릭터 슬롯을 초기화합니다.
    /// </summary>
    private void Awake()
    {
        InitSlots();
    }

    /// <summary>
    /// 캐릭터의 시각적 연출을 갱신합니다.
    /// </summary>
    private void Update()
    {
        if (m_slots == null)
            return;

        float _deltaTime = Time.unscaledDeltaTime;

        foreach (CharacterSlot _slot in m_slots)
        {
            UpdateSlot(_slot, _deltaTime);
        }
    }

    /// <summary>
    /// 캐릭터 위치에 해당하는 슬롯을 생성합니다.
    /// </summary>
    /// <returns>슬롯 초기화 성공 여부</returns>
    private bool InitSlots()
    {
        if (m_slots != null)
            return true;

        if (m_leftImage == null ||
            m_centerImage == null ||
            m_rightImage == null ||
            m_leftImage == m_centerImage ||
            m_leftImage == m_rightImage ||
            m_centerImage == m_rightImage)
        {
            Debug.LogWarning("캐릭터 슬롯이 올바르게 설정되지 않았습니다.");
            return false;
        }

        m_slots = new CharacterSlot[]
        {
            new CharacterSlot(m_centerImage),
            new CharacterSlot(m_leftImage),
            new CharacterSlot(m_rightImage)
        };

        foreach (CharacterSlot _slot in m_slots)
        {
            _slot.m_image.raycastTarget = false;
            ResetSlot(_slot);
        }

        return true;
    }

    /// <summary>
    /// 현재 대사에 설정된 캐릭터 연출을 적용합니다.
    /// </summary>
    /// <param name="argData">현재 대사 데이터</param>
    /// <returns>캐릭터 연출 처리 가능 여부</returns>
    public bool ApplyDialogue(DialogueData argData)
    {
        if (!InitSlots())
            return false;

        // 새로운 장면인 경우 기존 캐릭터 초기화
        if (argData.clearCharacters)
        {
            ClearCharacters();
        }

        // 이전 대사의 발화자 강조 및 연출 해제
        foreach (CharacterSlot _slot in m_slots)
        {
            _slot.m_isSpeaker = false;
            CancelEffect(_slot);
        }

        // 함께 등장하거나 퇴장하는 캐릭터 처리
        if (argData.characterCommands != null)
        {
            foreach (DialogueCharacterCommand _command in argData.characterCommands)
            {
                ApplyCommand(_command);
            }
        }

        // 현재 대사를 말하는 캐릭터 표시
        CharacterSlot _speaker = ShowCharacter(
            argData.characterData,
            argData.emotionType,
            argData.speakerPosition);

        // 현재 대사를 말하는 캐릭터 강조
        if (_speaker != null)
        {
            _speaker.m_isSpeaker = true;
            _speaker.m_effect = argData.speakerEffect;
            _speaker.m_effectTime = 0f;
        }

        return true;
    }

    /// <summary>
    /// 캐릭터에게 설정된 행동을 처리합니다.
    /// </summary>
    /// <param name="argCommand">캐릭터에게 적용할 행동 데이터</param>
    private void ApplyCommand(DialogueCharacterCommand argCommand)
    {
        switch (argCommand.action)
        {
            case DialogueCharacterAction.Show:
                ShowCharacter(
                    argCommand.characterData,
                    argCommand.emotionType,
                    argCommand.position);
                break;

            case DialogueCharacterAction.Hide:
                HideCharacter(argCommand.position);
                break;
        }
    }

    /// <summary>
    /// 지정된 위치에 해당하는 캐릭터 슬롯을 반환합니다.
    /// </summary>
    /// <param name="argPosition">캐릭터가 표시되는 위치</param>
    /// <returns>해당 위치의 캐릭터 슬롯</returns>
    private CharacterSlot GetSlot(DialogueCharacterPosition argPosition)
    {
        int _index = (int)argPosition;

        if (_index < 0 || _index >= m_slots.Length)
            return null;

        return m_slots[_index];
    }

    /// <summary>
    /// 지정된 위치에 캐릭터를 등장시킵니다.
    /// </summary>
    /// <param name="argCharacterData">등장할 캐릭터 데이터</param>
    /// <param name="argEmotionType">캐릭터의 감정 유형</param>
    /// <param name="argPosition">캐릭터가 표시되는 위치</param>
    /// <returns>캐릭터가 표시된 슬롯</returns>
    private CharacterSlot ShowCharacter(
        CharacterData argCharacterData,
        EmotionType argEmotionType,
        DialogueCharacterPosition argPosition)
    {
        if (argCharacterData == null)
            return null;

        CharacterSlot _slot = GetSlot(argPosition);

        if (_slot == null)
            return null;

        if (!argCharacterData.IsInit)
        {
            argCharacterData.Init();
        }

        Sprite _sprite = argCharacterData.GetCharImg(argEmotionType);

        if (_sprite == null)
        {
            Debug.LogWarning("캐릭터 이미지가 설정되지 않았습니다.");
            return null;
        }

        // 동일한 캐릭터가 다른 위치에 표시되고 있다면 퇴장 처리
        foreach (CharacterSlot _otherSlot in m_slots)
        {
            if (_otherSlot != _slot &&
                _otherSlot.m_characterData == argCharacterData)
            {
                HideSlot(_otherSlot);
            }
        }

        // 새로운 캐릭터가 등장하는 경우 연출 상태 초기화
        if (_slot.m_characterData != argCharacterData)
        {
            ResetSlot(_slot);
        }

        // 캐릭터 데이터 및 표정 설정
        _slot.m_characterData = argCharacterData;
        _slot.m_image.sprite = _sprite;
        _slot.m_isVisible = true;

        // 최초 등장 시 이미지가 갑자기 표시되는 현상 방지
        RenderSlot(_slot, Vector2.zero);

        _slot.m_image.enabled = true;

        return _slot;
    }

    /// <summary>
    /// 지정된 위치의 캐릭터를 퇴장시킵니다.
    /// </summary>
    /// <param name="argPosition">퇴장할 캐릭터의 위치</param>
    private void HideCharacter(DialogueCharacterPosition argPosition)
    {
        CharacterSlot _slot = GetSlot(argPosition);

        if (_slot == null)
            return;

        HideSlot(_slot);
    }

    /// <summary>
    /// 지정된 캐릭터 슬롯의 퇴장 상태를 설정합니다.
    /// </summary>
    /// <param name="argSlot">퇴장할 캐릭터 슬롯</param>
    private void HideSlot(CharacterSlot argSlot)
    {
        argSlot.m_isVisible = false;
        argSlot.m_isSpeaker = false;

        CancelEffect(argSlot);
    }

    /// <summary>
    /// 캐릭터 슬롯의 투명도 및 강조 상태를 갱신합니다.
    /// </summary>
    /// <param name="argSlot">갱신할 캐릭터 슬롯</param>
    /// <param name="argDeltaTime">현재 프레임의 경과 시간</param>
    private void UpdateSlot(CharacterSlot argSlot, float argDeltaTime)
    {
        // 퇴장 연출이 완료된 캐릭터 초기화
        if (!argSlot.m_isVisible && argSlot.m_alpha <= 0f)
        {
            if (argSlot.m_image.enabled)
            {
                ResetSlot(argSlot);
            }

            return;
        }

        float _targetAlpha = argSlot.m_isVisible ? 1f : 0f;
        float _targetFocus = argSlot.m_isSpeaker ? 1f : 0f;

        // 모든 연출이 완료된 슬롯은 갱신하지 않음
        if (argSlot.m_alpha == _targetAlpha &&
            argSlot.m_focus == _targetFocus &&
            argSlot.m_effect == DialogueCharacterEffect.None)
        {
            return;
        }

        float _transitionSpeed =
            argDeltaTime / Mathf.Max(0.01f, m_transitionDuration);

        // 등장 및 퇴장 연출 처리
        argSlot.m_alpha = Mathf.MoveTowards(
            argSlot.m_alpha,
            _targetAlpha,
            _transitionSpeed);

        // 현재 대사를 말하는 캐릭터 강조 처리
        argSlot.m_focus = Mathf.MoveTowards(
            argSlot.m_focus,
            _targetFocus,
            _transitionSpeed);

        // 캐릭터의 추가 연출 위치 계산
        Vector2 _offset = GetEffectOffset(argSlot, argDeltaTime);

        // 퇴장 완료 시 슬롯 초기화
        if (!argSlot.m_isVisible && argSlot.m_alpha <= 0f)
        {
            ResetSlot(argSlot);
            return;
        }

        RenderSlot(argSlot, _offset);
    }

    /// <summary>
    /// 캐릭터 슬롯의 시각적 상태를 UI에 적용합니다.
    /// </summary>
    /// <param name="argSlot">연출을 적용할 캐릭터 슬롯</param>
    /// <param name="argOffset">추가 연출에 사용되는 위치 보정값</param>
    private void RenderSlot(CharacterSlot argSlot, Vector2 argOffset)
    {
        // 현재 대사를 말하는 캐릭터의 밝기 계산
        float _brightness = Mathf.Lerp(
            m_nonSpeakerBrightness,
            1f,
            argSlot.m_focus);

        Color _color = argSlot.m_originColor;

        _color.r *= _brightness;
        _color.g *= _brightness;
        _color.b *= _brightness;
        _color.a *= argSlot.m_alpha;

        argSlot.m_image.color = _color;

        // 현재 대사를 말하는 캐릭터의 크기 계산
        float _scale = Mathf.Lerp(
            1f,
            m_speakerScale,
            argSlot.m_focus);

        argSlot.m_image.rectTransform.localScale =
            argSlot.m_originScale * _scale;

        // 캐릭터의 추가 연출 위치 설정
        argSlot.m_image.rectTransform.anchoredPosition =
            argSlot.m_originPosition + argOffset;
    }

    /// <summary>
    /// 캐릭터 연출에 사용되는 위치 보정값을 계산합니다.
    /// </summary>
    /// <param name="argSlot">현재 연출 중인 캐릭터 슬롯</param>
    /// <param name="argDeltaTime">현재 프레임의 경과 시간</param>
    /// <returns>캐릭터에게 적용할 위치 보정값</returns>
    private Vector2 GetEffectOffset(
        CharacterSlot argSlot,
        float argDeltaTime)
    {
        if (argSlot.m_effect == DialogueCharacterEffect.None)
            return Vector2.zero;

        argSlot.m_effectTime += argDeltaTime;

        float _progress = Mathf.Clamp01(
            argSlot.m_effectTime / Mathf.Max(0.01f, m_effectDuration));

        // 연출이 완료된 경우 초기 상태로 복귀
        if (_progress >= 1f)
        {
            argSlot.m_effect = DialogueCharacterEffect.None;
            argSlot.m_effectTime = 0f;

            return Vector2.zero;
        }

        switch (argSlot.m_effect)
        {
            case DialogueCharacterEffect.Shake:
            {
                float _offsetX =
                    Mathf.Sin(_progress * Mathf.PI * 8f) *
                    m_shakeDistance *
                    (1f - _progress);

                return new Vector2(_offsetX, 0f);
            }

            case DialogueCharacterEffect.Jump:
            {
                float _offsetY =
                    Mathf.Sin(_progress * Mathf.PI) *
                    m_jumpDistance;

                return new Vector2(0f, _offsetY);
            }
        }

        return Vector2.zero;
    }

    /// <summary>
    /// 현재 캐릭터에게 적용 중인 연출을 종료합니다.
    /// </summary>
    /// <param name="argSlot">연출을 종료할 캐릭터 슬롯</param>
    private void CancelEffect(CharacterSlot argSlot)
    {
        argSlot.m_effect = DialogueCharacterEffect.None;
        argSlot.m_effectTime = 0f;

        argSlot.m_image.rectTransform.anchoredPosition =
            argSlot.m_originPosition;
    }

    /// <summary>
    /// 지정된 캐릭터 슬롯을 초기 상태로 되돌립니다.
    /// </summary>
    /// <param name="argSlot">초기화할 캐릭터 슬롯</param>
    private void ResetSlot(CharacterSlot argSlot)
    {
        argSlot.m_characterData = null;
        argSlot.m_isVisible = false;
        argSlot.m_isSpeaker = false;
        argSlot.m_alpha = 0f;
        argSlot.m_focus = 0f;

        CancelEffect(argSlot);

        argSlot.m_image.enabled = false;
        argSlot.m_image.sprite = null;
        argSlot.m_image.color = argSlot.m_originColor;

        argSlot.m_image.rectTransform.localScale =
            argSlot.m_originScale;
    }

    /// <summary>
    /// 현재 화면에 표시되는 모든 캐릭터를 즉시 초기화합니다.
    /// </summary>
    public void ClearCharacters()
    {
        if (!InitSlots())
            return;

        foreach (CharacterSlot _slot in m_slots)
        {
            ResetSlot(_slot);
        }
    }
}
