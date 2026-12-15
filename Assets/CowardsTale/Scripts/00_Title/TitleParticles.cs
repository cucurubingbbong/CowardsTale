using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// 타이틀에 떠다니는 불씨와 마우스 잔불
/// </summary>
public class TitleParticles : MonoBehaviour
{
    /// <summary>
    /// 불씨와 잔불에 같이 쓸 그림
    /// </summary>
    [Header("불씨")]
    [SerializeField] private Texture2D m_emberTexture;

    /// <summary>
    /// 화면에 띄울 불씨 수
    /// </summary>
    [FormerlySerializedAs("emberCount")]
    [SerializeField, Range(1, 100)] private int m_emberCount = 40;

    /// <summary>
    /// 잔불을 띄울 최소 마우스 이동량(픽셀)
    /// </summary>
    [Header("마우스 효과")]
    [FormerlySerializedAs("mouseSensitivity")]
    [SerializeField] private float m_mouseSensitivity = 3f;

    /// <summary>
    /// 잔불 생성 간격(초)
    /// </summary>
    [FormerlySerializedAs("burstInterval")]
    [SerializeField] private float m_burstInterval = .06f;

    /// <summary>
    /// 동시에 띄울 수 있는 잔불 수
    /// </summary>
    private const int m_sparkPoolSize = 60;

    /// <summary>
    /// 마우스 좌표 변환용 캔버스
    /// </summary>
    private Canvas m_canvas;

    /// <summary>
    /// 어두운 배경 위의 불씨 영역
    /// </summary>
    private RectTransform m_layer;

    /// <summary>
    /// 배경 불씨
    /// </summary>
    private Particle[] m_embers;

    /// <summary>
    /// 마우스 이동 시 재사용할 잔불
    /// </summary>
    private Particle[] m_sparks;

    /// <summary>
    /// 다음 잔불 순서
    /// </summary>
    private int m_sparkCursor;

    /// <summary>
    /// 이전 프레임의 마우스 위치
    /// </summary>
    private Vector2 m_previousMouse;

    /// <summary>
    /// 이전 마우스 위치가 있는지
    /// </summary>
    private bool m_hasPreviousMouse;

    /// <summary>
    /// 마지막 잔불 생성 시각(초)
    /// </summary>
    private float m_lastBurstTime;

    /// <summary>
    /// 불씨 한 개의 이동과 밝기
    /// </summary>
    private sealed class Particle
    {
        /// <summary>
        /// 불씨 위치와 크기
        /// </summary>
        public RectTransform m_rect;

        /// <summary>
        /// 불씨 그림
        /// </summary>
        public RawImage m_image;

        /// <summary>
        /// 불씨 영역 중심 기준 시작점
        /// </summary>
        public Vector2 m_start;

        /// <summary>
        /// 사라질 때까지의 이동량
        /// </summary>
        public Vector2 m_travel;

        /// <summary>
        /// 생성 후 경과 시간(초)
        /// </summary>
        public float m_age;

        /// <summary>
        /// 유지 시간(초)
        /// </summary>
        public float m_lifetime;

        /// <summary>
        /// 기본 불투명도
        /// </summary>
        public float m_opacity;

        /// <summary>
        /// 밝기 변화의 시작 각도(라디안)
        /// </summary>
        public float m_phase;

        /// <summary>
        /// 밝게 빛날 남은 시간(초)
        /// </summary>
        public float m_flash;
    }

    /// <summary>
    /// 불씨와 잔불 초기화
    /// </summary>
    private void Start()
    {
        m_canvas = GetComponent<Canvas>();
        if (m_canvas == null || m_emberTexture == null)
        {
            Debug.LogError("타이틀 캔버스와 불씨 그림 연결 확인", this);
            enabled = false;
            return;
        }

        CreateLayer();
        m_embers = new Particle[m_emberCount];
        for (int _i = 0; _i < m_embers.Length; _i++)
        {
            m_embers[_i] = CreateParticle("White Ember");
            ResetEmber(m_embers[_i], true);
        }

        m_sparks = new Particle[m_sparkPoolSize];
        for (int _i = 0; _i < m_sparks.Length; _i++)
        {
            m_sparks[_i] = CreateParticle("Mouse Spark");
            m_sparks[_i].m_image.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 캔버스 크기에 맞춰 불씨 영역 생성
    /// </summary>
    private void CreateLayer()
    {
        // 화면 전체에 표시
        GameObject _layer = new GameObject("TitleVFX", typeof(RectTransform));
        m_layer = _layer.GetComponent<RectTransform>();
        m_layer.SetParent(transform, false);
        m_layer.anchorMin = Vector2.zero;
        m_layer.anchorMax = Vector2.one;
        m_layer.offsetMin = Vector2.zero;
        m_layer.offsetMax = Vector2.zero;

        // 배경 위 , 메뉴 아래
        Transform _shade = transform.Find("DarkShade");
        if (_shade != null) m_layer.SetSiblingIndex(_shade.GetSiblingIndex() + 1);
    }

    /// <summary>
    /// 불씨 그림 연결
    /// </summary>
    /// <param name="argName">불씨 오브젝트 이름</param>
    /// <returns>마우스 입력을 받지 않는 불씨</returns>
    private Particle CreateParticle(string argName)
    {
        // 타이틀 재질과 같은 텍스처 사용
        GameObject _obj = new GameObject(argName, typeof(RectTransform), typeof(RawImage));
        RawImage _image = _obj.GetComponent<RawImage>();
        _image.rectTransform.SetParent(m_layer, false);
        _image.texture = m_emberTexture;
        _image.raycastTarget = false;
        return new Particle { m_rect = _image.rectTransform, m_image = _image };
    }

    /// <summary>
    /// 배경 불씨 위치와 밝기 초기화
    /// </summary>
    /// <param name="argEmber">다시 띄울 불씨</param>
    /// <param name="argRandomAge">첫 화면에서 시작 시간 분산 여부</param>
    private void ResetEmber(Particle argEmber, bool argRandomAge)
    {
        // 화면 안의 임의 위치에서 위로 이동
        Vector2 _half = m_layer.rect.size * .5f;
        argEmber.m_start = new Vector2(Random.Range(-_half.x, _half.x), Random.Range(-_half.y, _half.y));
        argEmber.m_travel = new Vector2(Random.Range(-90f, 90f), Random.Range(140f, 300f));
        argEmber.m_lifetime = Random.Range(5f, 11f);
        argEmber.m_age = argRandomAge ? Random.Range(0f, argEmber.m_lifetime) : 0f;
        argEmber.m_opacity = Random.Range(.45f, .75f);
        argEmber.m_phase = Random.Range(0f, Mathf.PI * 2f);
        argEmber.m_flash = 0f;

        // 세로로 긴 불씨
        float _size = Random.Range(8f, 14f);
        argEmber.m_rect.sizeDelta = new Vector2(_size * 3f, _size * 5f);
    }

    /// <summary>
    /// 게임 속도와 관계없이 불씨 갱신
    /// </summary>
    private void Update()
    {
        UpdateEmbers(Time.unscaledDeltaTime);
        UpdateSparks(Time.unscaledDeltaTime);
        UpdateMouse();
    }

    /// <summary>
    /// 배경 불씨 이동과 깜빡임
    /// </summary>
    /// <param name="argDeltaTime">이번 프레임 경과 시간(초)</param>
    private void UpdateEmbers(float argDeltaTime)
    {
        foreach (Particle _ember in m_embers)
        {
            _ember.m_age += argDeltaTime;
            _ember.m_flash = Mathf.Max(0f, _ember.m_flash - argDeltaTime);
            if (_ember.m_age >= _ember.m_lifetime) ResetEmber(_ember, false);

            // 처음 15%와 마지막 25%는 천천히 밝기 변경
            float _t = _ember.m_age / _ember.m_lifetime;
            _ember.m_rect.anchoredPosition = _ember.m_start + _ember.m_travel * _t;
            float _fade = Mathf.Clamp01(_t / .15f) * Mathf.Clamp01((1f - _t) / .25f);
            float _pulse = .8f + .2f * Mathf.Sin(Time.unscaledTime * 3f + _ember.m_phase);
            float _alpha = _ember.m_flash > 0f ? .95f : _ember.m_opacity * _fade * _pulse;
            _ember.m_image.color = new Color(1f, .92f, .78f, _alpha);
        }
    }

    /// <summary>
    /// 잔불 감속과 사라짐
    /// </summary>
    /// <param name="argDeltaTime">이번 프레임 경과 시간(초)</param>
    private void UpdateSparks(float argDeltaTime)
    {
        foreach (Particle _spark in m_sparks)
        {
            if (!_spark.m_image.gameObject.activeSelf) continue;

            // 끝에 가까울수록 속도와 밝기 감소
            _spark.m_age += argDeltaTime;
            float _t = Mathf.Clamp01(_spark.m_age / _spark.m_lifetime);
            float _alpha = (1f - _t) * (1f - _t);
            _spark.m_rect.anchoredPosition = _spark.m_start + _spark.m_travel * (1f - _alpha);
            _spark.m_image.color = new Color(1f, .9f, .75f, _alpha);
            if (_t >= 1f) _spark.m_image.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 마우스 이동량에 따라 잔불 표시
    /// </summary>
    private void UpdateMouse()
    {
        // 화면을 벗어나면 이전 위치 초기화
        if (!IsMousePosition(out Vector2 _mouse) || _mouse.x < 0 || _mouse.y < 0 ||
            _mouse.x > Screen.width || _mouse.y > Screen.height)
        {
            m_hasPreviousMouse = false;
            return;
        }

        if (!m_hasPreviousMouse)
        {
            m_previousMouse = _mouse;
            m_hasPreviousMouse = true;
            return;
        }

        // 이전 프레임부터 움직인 거리
        Vector2 _delta = _mouse - m_previousMouse;
        m_previousMouse = _mouse;
        if (_delta.magnitude < m_mouseSensitivity || Time.unscaledTime - m_lastBurstTime < m_burstInterval) return;

        // 캔버스 기준 좌표와 이동량
        Camera _camera = m_canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : m_canvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_layer, _mouse, _camera, out Vector2 _local)) return;
        m_lastBurstTime = Time.unscaledTime;
        _delta /= Mathf.Max(1f, m_canvas.scaleFactor);
        for (int _i = 0; _i < 3; _i++) SpawnSpark(_local, _delta);

        // 배경 불씨도 잠깐 밝게 표시
        for (int _i = 0; _i < 3; _i++) m_embers[Random.Range(0, m_embers.Length)].m_flash = .2f;
    }

    /// <summary>
    /// 마우스 위치에서 잔불 재사용
    /// </summary>
    /// <param name="argPosition">불씨 영역 기준 마우스 위치</param>
    /// <param name="argDelta">캔버스 기준 마우스 이동량</param>
    private void SpawnSpark(Vector2 argPosition, Vector2 argDelta)
    {
        // 마지막 잔불 다음은 첫 번째부터
        Particle _spark = m_sparks[m_sparkCursor];
        m_sparkCursor = (m_sparkCursor + 1) % m_sparks.Length;
        _spark.m_start = argPosition;
        _spark.m_travel = argDelta * 5f + new Vector2(Random.Range(-55f, 55f), Random.Range(35f, 115f));
        _spark.m_lifetime = Random.Range(.55f, 1f);
        _spark.m_age = 0f;

        // 이전 잔불 위치와 밝기 초기화
        float _size = Random.Range(2f, 5f);
        _spark.m_rect.sizeDelta = new Vector2(_size * 3f, _size * 5f);
        _spark.m_rect.anchoredPosition = argPosition;
        _spark.m_image.color = Color.white;
        _spark.m_image.gameObject.SetActive(true);
    }

    /// <summary>
    /// 현재 마우스 위치 확인
    /// </summary>
    /// <param name="argPosition">화면 왼쪽 아래 기준 위치(픽셀)</param>
    /// <returns>마우스 위치를 읽을 수 있는지</returns>
    private bool IsMousePosition(out Vector2 argPosition)
    {
        argPosition = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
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
