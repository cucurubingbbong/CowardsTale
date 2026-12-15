using UnityEngine;
using UnityEngine.Serialization;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// 타이틀 배경 이동과 시선 처리
/// </summary>
public class TitleParallax : MonoBehaviour
{
    /// <summary>
    /// 배경 이미지
    /// </summary>
    [Header("배경")]
    [FormerlySerializedAs("background")]
    [SerializeField] private RectTransform m_background;

    /// <summary>
    /// 마우스 좌우 이동 폭
    /// </summary>
    [Header("마우스 이동")]
    [FormerlySerializedAs("mouseMoveX")]
    [SerializeField] private float m_mouseMoveX = 32f;

    /// <summary>
    /// 마우스 상하 이동 폭
    /// </summary>
    [FormerlySerializedAs("mouseMoveY")]
    [SerializeField] private float m_mouseMoveY = 20f;

    /// <summary>
    /// 배경 이동 속도
    /// </summary>
    [FormerlySerializedAs("smoothSpeed")]
    [SerializeField] private float m_smoothSpeed = 10f;

    /// <summary>
    /// 자동 이동 대기 시간(초)
    /// </summary>
    [Header("자동 이동")]
    [FormerlySerializedAs("idleDelay")]
    [SerializeField] private float m_idleDelay = 1.8f;

    /// <summary>
    /// 자동 이동 시 좌우 이동 폭
    /// </summary>
    [FormerlySerializedAs("ambientX")]
    [SerializeField] private float m_ambientX = 40f;

    /// <summary>
    /// 자동 이동 시 상하 이동 폭
    /// </summary>
    [FormerlySerializedAs("ambientY")]
    [SerializeField] private float m_ambientY = 24f;

    /// <summary>
    /// 배경 시작 위치
    /// </summary>
    private Vector2 m_originalPosition;

    /// <summary>
    /// 이전 마우스 위치
    /// </summary>
    private Vector2 m_previousMouse;

    /// <summary>
    /// 마지막으로 마우스를 움직인 시각
    /// </summary>
    private float m_lastMouseMoveTime;

    /// <summary>
    /// 이전 마우스 위치가 있는지
    /// </summary>
    private bool m_hasPreviousMouse;

    /// <summary>
    /// 마우스 위치 , 시선 비율 , 경과 시간
    /// </summary>
    private static readonly int m_artState = Shader.PropertyToID("_ArtState");

    /// <summary>
    /// 움직이는 원화 이미지
    /// </summary>
    private UnityEngine.UI.Image m_artwork;

    /// <summary>
    /// 씬에 연결한 원본 머티리얼
    /// </summary>
    private Material m_originalMaterial;

    /// <summary>
    /// 현재 배경에서만 사용하는 머티리얼
    /// </summary>
    private Material m_runtimeMaterial;

    /// <summary>
    /// 원화 왼쪽 위 기준 마우스 위치(0~1)
    /// </summary>
    private Vector2 m_pointer;

    /// <summary>
    /// 마우스 진입과 이탈 시 시선 반영 비율
    /// </summary>
    private float m_gazeWeight;

    /// <summary>
    /// 배경의 시작 위치와 이미지 확인
    /// </summary>
    private void Awake()
    {
        if (m_background == null)
        {
            Debug.LogError("Background가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        m_originalPosition = m_background.anchoredPosition;
        m_artwork = m_background.GetComponent<UnityEngine.UI.Image>();
    }

    /// <summary>
    /// 마우스 상태 초기화와 원화 머티리얼 복제
    /// </summary>
    private void OnEnable()
    {
        m_lastMouseMoveTime = Time.unscaledTime;
        m_hasPreviousMouse = false;
        m_gazeWeight = 0f;

        if (m_artwork == null || !m_artwork.material.HasProperty(m_artState)) return;

        m_originalMaterial = m_artwork.material;
        m_runtimeMaterial = new Material(m_originalMaterial);
        m_artwork.material = m_runtimeMaterial;
    }

    /// <summary>
    /// 원본 머티리얼 복원과 복제본 해제
    /// </summary>
    private void OnDisable()
    {
        if (m_runtimeMaterial == null) return;

        if (m_artwork != null && m_artwork.material == m_runtimeMaterial)
            m_artwork.material = m_originalMaterial;

        Destroy(m_runtimeMaterial);
        m_runtimeMaterial = null;
    }

    /// <summary>
    /// 마우스와 유휴 시간에 따른 배경 이동
    /// </summary>
    private void Update()
    {
        // 시간 배율과 무관한 배경 이동
        float _time = Time.unscaledTime;
        Vector2 _targetPosition;

        // 게임 화면 안에 있는지
        bool _mouseInside = IsMousePosition(out Vector2 _mouse)
            && _mouse.x >= 0
            && _mouse.x <= Screen.width
            && _mouse.y >= 0
            && _mouse.y <= Screen.height;

        if (_mouseInside)
        {
            if (!m_hasPreviousMouse ||
                (_mouse - m_previousMouse).sqrMagnitude > 1f)
            {
                m_lastMouseMoveTime = _time;
            }

            m_previousMouse = _mouse;
            m_hasPreviousMouse = true;
        }
        else
        {
            m_hasPreviousMouse = false;
        }

        if (_mouseInside && _time - m_lastMouseMoveTime < m_idleDelay)
        {
            // 화면 중앙 기준 -0.5 ~ 0.5
            float _x = _mouse.x / Screen.width - 0.5f;
            float _y = _mouse.y / Screen.height - 0.5f;

            _targetPosition = m_originalPosition + new Vector2(
                _x * m_mouseMoveX * 2f,
                _y * m_mouseMoveY * 2f
            );
        }
        else
        {
            _targetPosition = m_originalPosition + new Vector2(
                Mathf.Sin(_time * 0.35f) * m_ambientX,
                Mathf.Cos(_time * 0.28f) * m_ambientY
            );
        }

        // 프레임 간격에 따른 보간 비율
        float _smooth = 1f -
            Mathf.Exp(-m_smoothSpeed * Time.unscaledDeltaTime);

        m_background.anchoredPosition = Vector2.Lerp(
            m_background.anchoredPosition,
            _targetPosition,
            _smooth
        );

        if (m_runtimeMaterial != null)
            AnimateArtwork(_mouse, _mouseInside && Application.isFocused, _time, _smooth);
    }

    /// <summary>
    /// 시선 위치와 배경 효과 시간 갱신
    /// </summary>
    /// <param name="argMouse">화면 픽셀 좌표</param>
    /// <param name="argInside">창 안에 포인터가 있는지</param>
    /// <param name="argTime">시간 배율과 무관한 경과 시간(초)</param>
    /// <param name="argSmooth">한 프레임의 보간 비율</param>
    private void AnimateArtwork(Vector2 argMouse, bool argInside, float argTime, float argSmooth)
    {
        if (m_artwork == null || !m_artwork.isActiveAndEnabled) return;

        // 현재 캔버스의 투영 기준
        Canvas _canvas = m_artwork.canvas;
        if (_canvas == null) return;

        // 오버레이 캔버스는 카메라 생략
        Camera _camera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

        // 배경 이동과 캔버스 배율을 반영한 로컬 위치
        if (argInside && RectTransformUtility.ScreenPointToLocalPointInRectangle(
            m_background, argMouse, _camera, out Vector2 _local))
        {
            // 셰이더 원점은 왼쪽 위
            Vector2 _target = Rect.PointToNormalized(m_background.rect, _local);
            _target.y = 1f - _target.y;
            m_pointer = m_gazeWeight > 0f ? Vector2.Lerp(m_pointer, _target, argSmooth) : _target;
        }

        m_gazeWeight = Mathf.MoveTowards(m_gazeWeight, argInside ? 1f : 0f, argSmooth);
        m_runtimeMaterial.SetVector(m_artState, new Vector4(m_pointer.x, m_pointer.y, m_gazeWeight, argTime));
    }

    /// <summary>
    /// 현재 마우스 위치
    /// </summary>
    /// <param name="argPosition">화면 좌표(픽셀) , 입력 장치가 없으면 영벡터</param>
    /// <returns>마우스 위치를 읽었는지</returns>
    private bool IsMousePosition(out Vector2 argPosition)
    {
        argPosition = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null)
            return false;

        argPosition = Mouse.current.position.ReadValue();
        return true;

#elif ENABLE_LEGACY_INPUT_MANAGER
        argPosition = Input.mousePosition;
        return true;
#else
        return false;
#endif
    }
}
