using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 파이 메뉴 버튼 표시와 마우스 강조
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class BattleSector : MaskableGraphic, ICanvasRaycastFilter, IPointerEnterHandler, IPointerExitHandler
{
    /// <summary>
    /// 오른쪽에서 반시계 방향으로 잰 중심각(도)
    /// </summary>
    [SerializeField] private float m_angle;

    /// <summary>
    /// 부채꼴의 전체 각도(도)
    /// </summary>
    [SerializeField, Range(1f, 360f)] private float m_span = 118f;

    /// <summary>
    /// 바깥 반지름 대비 중앙 구멍 비율
    /// </summary>
    [SerializeField, Range(0f, .95f)] private float m_inner = .25f;

    /// <summary>
    /// 강조 시 이동할 거리 , 0이면 고정
    /// </summary>
    [SerializeField, Min(0f)] private float m_hoverDistance;

    /// <summary>
    /// 버튼 강조 시간(초)
    /// </summary>
    [SerializeField, Min(.01f)] private float m_hoverTime = .12f;

    /// <summary>
    /// 커서가 올라온 상태
    /// </summary>
    private bool m_pointed;

    /// <summary>
    /// 강조 진행도 , 0 ~ 1
    /// </summary>
    private float m_progress;

    /// <summary>
    /// 기본 위치에서 밀려난 거리와 방향
    /// </summary>
    private Vector2 m_offset;

    /// <summary>
    /// 중심에서 외곽까지의 거리
    /// </summary>
    private float IsRadius => Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) * .5f;

    /// <summary>
    /// 조각 강조 시작
    /// </summary>
    /// <param name="argEvent">커서 진입 정보</param>
    public void OnPointerEnter(PointerEventData argEvent) => m_pointed = true;

    /// <summary>
    /// 조각 복귀 시작
    /// </summary>
    /// <param name="argEvent">커서 이탈 정보</param>
    public void OnPointerExit(PointerEventData argEvent) => m_pointed = false;

    /// <summary>
    /// 전투가 멈춰도 부채꼴 중심 방향으로 이동
    /// </summary>
    private void Update()
    {
        if (m_hoverDistance <= 0f) return;
        // 커서가 빠르게 오가면 현재 위치에서 반대로 이동
        float _end = m_pointed ? 1f : 0f;
        if (m_progress == _end) return;
        m_progress = Mathf.MoveTowards(m_progress, _end, Time.unscaledDeltaTime / m_hoverTime);
        float _angle = m_angle * Mathf.Deg2Rad;
        // 부채꼴 중심 방향으로 밀어낼 거리
        Vector2 _direction = new Vector2(Mathf.Cos(_angle), Mathf.Sin(_angle));
        Vector2 _offset = _direction * Mathf.SmoothStep(0f, m_hoverDistance, m_progress);
        rectTransform.anchoredPosition += _offset - m_offset;
        m_offset = _offset;
    }

    /// <summary>
    /// 선택 직후 메뉴를 닫아도 원래 위치로 복귀
    /// </summary>
    protected override void OnDisable()
    {
        if (m_progress > 0f) rectTransform.anchoredPosition -= m_offset;
        m_offset = Vector2.zero;
        m_progress = 0f;
        m_pointed = false;
        base.OnDisable();
    }

    /// <summary>
    /// 기본 위치와 강조된 조각 안쪽만 입력 허용
    /// </summary>
    /// <param name="argPoint">화면 좌표</param>
    /// <param name="argCamera">이벤트 카메라</param>
    /// <returns>중앙과 버튼 사이의 틈을 제외한 영역인지</returns>
    public bool IsRaycastLocationValid(Vector2 argPoint, Camera argCamera)
    {
        // 배경 원은 바깥으로 나온 자식 버튼의 입력도 허용
        if (!raycastTarget) return true;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, argPoint, argCamera,
            out Vector2 _local)) return false;
        _local -= rectTransform.rect.center;
        return IsInside(_local) || (m_progress > 0f && IsInside(_local + m_offset));
    }

    /// <summary>
    /// 안쪽 원과 옆 조각을 제외한 범위
    /// </summary>
    /// <param name="argPoint">조각 중심 기준의 커서 위치</param>
    /// <returns>반지름과 각도가 모두 범위 안인지</returns>
    private bool IsInside(Vector2 argPoint)
    {
        // 부채꼴 중심선에서 벗어난 각도
        float _angle = Mathf.Atan2(argPoint.y, argPoint.x) * Mathf.Rad2Deg;
        float _radius = IsRadius;
        float _distance = argPoint.magnitude;
        return _distance >= m_inner * _radius && _distance <= _radius
            && Mathf.Abs(Mathf.DeltaAngle(m_angle, _angle)) <= m_span * .5f;
    }

    /// <summary>
    /// 안쪽과 바깥쪽 정점을 연결해 부채꼴 생성
    /// </summary>
    /// <param name="argMesh">UI 메시 버퍼</param>
    protected override void OnPopulateMesh(VertexHelper argMesh)
    {
        argMesh.Clear();
        // 호 길이에 따른 분할 수
        int _steps = Mathf.CeilToInt(m_span / 3f);
        for (int _i = 0; _i <= _steps; _i++)
        {
            // 한 구간의 양쪽 반지름
            float _rad = (m_angle + m_span * ((float)_i / _steps - .5f)) * Mathf.Deg2Rad;
            Vector2 _ray = new Vector2(Mathf.Cos(_rad), Mathf.Sin(_rad)) * IsRadius;
            int _start = argMesh.currentVertCount;
            argMesh.AddVert(rectTransform.rect.center + _ray * m_inner, color, Vector2.zero);
            argMesh.AddVert(rectTransform.rect.center + _ray, color, Vector2.zero);
            if (_i == 0) continue;
            argMesh.AddTriangle(_start - 2, _start, _start - 1);
            argMesh.AddTriangle(_start - 1, _start, _start + 1);
        }
    }
}
