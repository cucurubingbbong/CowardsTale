using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FieldAnimationController : MonoBehaviour
{
    [Header("방향별 SD 스프라이트")]
    [SerializeField] private Sprite m_upSprite;
    [SerializeField] private Sprite m_downSprite;
    [SerializeField] private Sprite m_leftSprite;
    [SerializeField] private Sprite m_rightSprite;

    // 플레이어의 SD 이미지를 표시하는 렌더러
    [SerializeField] private SpriteRenderer m_spriteRenderer;

    /// <summary>
    /// 스프라이트 렌더러를 가져오고 아래쪽을 바라보도록 초기화
    /// </summary>
    private void Awake()
    {
        m_spriteRenderer = GetComponent<SpriteRenderer>();
        m_spriteRenderer.sprite = m_downSprite;
    }

    private void LateUpdate()
    {
        InputManager _inputManager = InputManager.Instance;
        if (_inputManager == null || _inputManager.CurrentState != InputState.Game) return;

        Vector2 _input = _inputManager.MoveInput;
        if (_input.sqrMagnitude <= 0.01f) return;

        UpdateDirectionSprite(_input);
    }

    /// <summary>
    /// 이동 입력에 해당하는 방향의 스프라이트를 표시
    /// </summary>
    /// <param name="argInput">플레이어의 이동 입력 벡터</param>
    private void UpdateDirectionSprite(Vector2 argInput)
    {
        Sprite _sprite;

        if (Mathf.Abs(argInput.x) >= Mathf.Abs(argInput.y)) _sprite = argInput.x > 0f ? m_rightSprite : m_leftSprite;

        else _sprite = argInput.y > 0f ? m_upSprite : m_downSprite;

        if (m_spriteRenderer.sprite != _sprite) m_spriteRenderer.sprite = _sprite;
    }
}