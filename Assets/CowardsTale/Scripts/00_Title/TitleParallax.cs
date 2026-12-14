
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// 타이틀 배경 이동과 원화 기준 포인터 전달
/// </summary>
public class TitleParallax : MonoBehaviour
{
    [Header("움직일 배경 이미지")]
    [SerializeField] private RectTransform background;

    [Header("마우스 이동 강도")]
    [SerializeField] private float mouseMoveX = 32f;
    [SerializeField] private float mouseMoveY = 20f;

    [Header("부드러운 움직임")]
    [SerializeField] private float smoothSpeed = 10f;

    [Header("자동 배경 움직임")]
    [SerializeField] private float idleDelay = 1.8f;
    [SerializeField] private float ambientX = 40f;
    [SerializeField] private float ambientY = 24f;

    private Vector2 originalPosition;
    private Vector2 previousMouse;
    private float lastMouseMoveTime;
    private bool hasPreviousMouse;

    /// <summary>원화 좌표, 시선 비중, 경과 시간</summary>
    private static readonly int m_artState = Shader.PropertyToID("_ArtState");

    /// <summary>움직이는 원화 이미지</summary>
    private UnityEngine.UI.Image m_artwork;

    /// <summary>씬에 연결한 원본 머티리얼</summary>
    private Material m_originalMaterial;

    /// <summary>현재 배경에서만 사용하는 머티리얼</summary>
    private Material m_runtimeMaterial;

    /// <summary>원화 왼쪽 위 기준 포인터 위치, 0~1</summary>
    private Vector2 m_pointer;

    /// <summary>마우스 진입과 이탈 시 시선 반영 비율</summary>
    private float m_gazeWeight;

    /// <summary>배경의 시작 위치와 이미지 확인</summary>
    private void Awake()
    {
        if (background == null)
        {
            Debug.LogError("Background가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        originalPosition = background.anchoredPosition;
        m_artwork = background.GetComponent<UnityEngine.UI.Image>();
    }

    /// <summary>마우스 상태 초기화와 원화 머티리얼 복제</summary>
    private void OnEnable()
    {
        lastMouseMoveTime = Time.unscaledTime;
        hasPreviousMouse = false;
        m_gazeWeight = 0f;

        if (m_artwork == null || !m_artwork.material.HasProperty(m_artState)) return;

        m_originalMaterial = m_artwork.material;
        m_runtimeMaterial = new Material(m_originalMaterial);
        m_artwork.material = m_runtimeMaterial;
    }

    /// <summary>원본 머티리얼 복원과 복제본 해제</summary>
    private void OnDisable()
    {
        if (m_runtimeMaterial == null) return;

        if (m_artwork != null && m_artwork.material == m_runtimeMaterial)
            m_artwork.material = m_originalMaterial;

        Destroy(m_runtimeMaterial);
        m_runtimeMaterial = null;
    }

    /// <summary>마우스와 유휴 시간에 따른 배경 이동</summary>
    private void Update()
    {
        float time = Time.unscaledTime;
        Vector2 targetPosition;

        bool mouseInside = TryGetMouse(out Vector2 mouse)
            && mouse.x >= 0
            && mouse.x <= Screen.width
            && mouse.y >= 0
            && mouse.y <= Screen.height;

        if (mouseInside)
        {
            if (!hasPreviousMouse ||
                (mouse - previousMouse).sqrMagnitude > 1f)
            {
                lastMouseMoveTime = time;
            }

            previousMouse = mouse;
            hasPreviousMouse = true;
        }
        else
        {
            hasPreviousMouse = false;
        }

        if (mouseInside && time - lastMouseMoveTime < idleDelay)
        {
            float nx = mouse.x / Screen.width - 0.5f;
            float ny = mouse.y / Screen.height - 0.5f;

            targetPosition = originalPosition + new Vector2(
                nx * mouseMoveX * 2f,
                ny * mouseMoveY * 2f
            );
        }
        else
        {
            targetPosition = originalPosition + new Vector2(
                Mathf.Sin(time * 0.35f) * ambientX,
                Mathf.Cos(time * 0.28f) * ambientY
            );
        }

        float smooth = 1f -
            Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime);

        background.anchoredPosition = Vector2.Lerp(
            background.anchoredPosition,
            targetPosition,
            smooth
        );

        if (m_runtimeMaterial != null)
            AnimateArtwork(mouse, mouseInside && Application.isFocused, time, smooth);
    }

    /// <summary>이동한 배경 기준 시선과 바람, 조명 시간 갱신</summary>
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

        Camera _camera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

        // 배경 이동과 캔버스 배율을 반영한 로컬 위치
        if (argInside && RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, argMouse, _camera, out Vector2 _local))
        {
            // 셰이더 원점은 왼쪽 위
            Vector2 _target = Rect.PointToNormalized(background.rect, _local);
            _target.y = 1f - _target.y;
            m_pointer = m_gazeWeight > 0f ? Vector2.Lerp(m_pointer, _target, argSmooth) : _target;
        }

        m_gazeWeight = Mathf.MoveTowards(m_gazeWeight, argInside ? 1f : 0f, argSmooth);
        m_runtimeMaterial.SetVector(m_artState, new Vector4(m_pointer.x, m_pointer.y, m_gazeWeight, argTime));
    }

    private bool TryGetMouse(out Vector2 position)
    {
        position = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null)
            return false;

        position = Mouse.current.position.ReadValue();
        return true;

#elif ENABLE_LEGACY_INPUT_MANAGER
        position = Input.mousePosition;
        return true;
#else
        return false;
#endif
    }
}
