using UnityEngine;

/// <summary>
/// 빌보드의 화면 잘림 방지와 발밑 그림자 동기화
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(100)]
public sealed class SpriteBillboard : MonoBehaviour
{
    /// <summary>
    /// 같은 부모 아래의 그림자 표시, 아이템과 잔상은 생략
    /// </summary>
    [Header("바닥 그림자")]
    [SerializeField] private SpriteRenderer m_shadow;

    /// <summary>
    /// 그림자를 투영할 수평 바닥
    /// </summary>
    [SerializeField] private Transform m_ground;

    /// <summary>
    /// 공용 머티리얼의 그림자 표시 여부
    /// </summary>
    private static readonly int m_shadowId = Shader.PropertyToID("_GroundShadow");

    /// <summary>
    /// 현재 그림과 색상을 소유하는 렌더러
    /// </summary>
    private SpriteRenderer m_view;

    /// <summary>
    /// 마지막으로 표시 범위를 계산한 스프라이트
    /// </summary>
    private Sprite m_lastSprite;

    /// <summary>
    /// 그림자 렌더러 전용 셰이더 값
    /// </summary>
    private MaterialPropertyBlock m_shadowProperties;

    /// <summary>
    /// 표시와 그림자의 좌표계 확인
    /// </summary>
    private void Awake()
    {
        m_view = GetComponent<SpriteRenderer>();
        if (m_shadow == null) return;

        if (m_shadow == m_view || m_shadow.transform.parent != transform.parent || m_ground == null)
        {
            Debug.LogError("같은 부모 아래의 별도 그림자와 바닥을 연결해 주세요.", this);
            m_shadow = null;
            return;
        }

        m_shadowProperties = new MaterialPropertyBlock();
    }

    /// <summary>
    /// 방향 전환과 합 연출 이후에 표시 범위와 그림자 갱신
    /// </summary>
    private void LateUpdate()
    {
        // 그림이 바뀔 때만 새 피벗과 크기 반영
        Sprite _sprite = m_view.sprite;
        if (m_lastSprite != _sprite)
        {
            m_lastSprite = _sprite;
            if (_sprite != null) BindSprite(_sprite);
        }

        if (m_shadow == null) return;

        m_shadow.enabled = m_view.enabled && _sprite != null && m_ground != null;
        if (!m_shadow.enabled) return;

        // 돌진 중에는 유닛 루트가 아닌 실제 발 위치를 따라감
        Vector3 _foot = transform.position;
        _foot.y = m_ground.position.y;
        m_shadow.transform.SetPositionAndRotation(_foot, transform.rotation);
        m_shadow.transform.localScale = transform.localScale;
        m_shadow.flipX = m_view.flipX;
        m_shadow.flipY = m_view.flipY;
        m_shadow.color = m_view.color;
    }

    /// <summary>
    /// 피벗에서 가장 먼 모서리까지의 회전 범위와 그림자 연결
    /// </summary>
    /// <param name="argSprite">현재 방향의 원본 스프라이트</param>
    private void BindSprite(Sprite argSprite)
    {
        // 셰이더에서 회전한 정점도 카메라 컬링 범위에 포함
        Bounds _bounds = argSprite.bounds;
        Vector3 _edge = Vector3.Max(_bounds.max, -_bounds.min);
        m_view.localBounds = new Bounds(Vector3.zero, Vector3.one * (2f * _edge.magnitude));
        if (m_shadow == null) return;

        m_shadow.sprite = argSprite;
        m_shadow.localBounds = m_view.localBounds;
        m_shadow.sharedMaterial = m_view.sharedMaterial;
        m_shadow.GetPropertyBlock(m_shadowProperties);
        m_shadowProperties.SetFloat(m_shadowId, 1f);
        m_shadow.SetPropertyBlock(m_shadowProperties);
    }

    /// <summary>
    /// 기본 표시 범위 복원과 전용 그림자 해제
    /// </summary>
    private void OnDisable()
    {
        m_lastSprite = null;
        m_view.ResetLocalBounds();
        if (m_shadow == null) return;

        m_shadow.enabled = false;
        m_shadow.ResetLocalBounds();
        m_shadow.SetPropertyBlock(null);
    }
}
