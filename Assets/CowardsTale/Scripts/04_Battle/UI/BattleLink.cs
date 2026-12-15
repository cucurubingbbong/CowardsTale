using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 플레이어와 적 슬롯 사이의 연결선
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class BattleLink : MaskableGraphic
{
    /// <summary>
    /// 연결선 높이
    /// </summary>
    [SerializeField] private float m_lift = 140f;

    /// <summary>
    /// 적 슬롯을 가리키는 화살촉
    /// </summary>
    [SerializeField] private Image m_tip;

    /// <summary>
    /// 곡선 중간을 위로 당기는 거리
    /// </summary>
    private Vector2 m_offset;

    /// <summary>
    /// 플레이어 쪽 시작점
    /// </summary>
    private Vector2 m_start;

    /// <summary>
    /// 화살촉 안쪽의 선 끝점
    /// </summary>
    private Vector2 m_end;

    /// <summary>
    /// 연결 대상 갱신
    /// </summary>
    /// <param name="argStart">플레이어의 화면 위치</param>
    /// <param name="argEnd">적 슬롯 또는 커서의 화면 위치</param>
    /// <param name="argClash">합 예고 여부</param>
    public void Connect(Vector2 argStart, Vector2 argEnd, bool argClash)
    {
        // 캔버스 배율을 제거한 좌표
        Vector2 _from = rectTransform.InverseTransformPoint(argStart);
        Vector2 _to = rectTransform.InverseTransformPoint(argEnd);
        color = argClash ? new Color(.36f, .86f, 1f) : new Color(1f, .83f, .27f);
        m_tip.color = color;
        if (m_start == _from && m_tip.rectTransform.anchoredPosition == _to && m_tip.enabled) return;

        // 가까운 대상은 선과 화살촉 숨김
        Vector2 _gap = _to - _from;
        if (_gap.sqrMagnitude < 1600f)
        {
            if (!m_tip.enabled) return;
            m_tip.enabled = false;
            SetVerticesDirty();
            return;
        }

        // 끝점의 접선 방향으로 화살촉 회전
        m_offset = Vector2.up * Mathf.Min(m_lift, _gap.magnitude * .45f);
        Vector2 _dir = (_gap - m_offset * 2f).normalized;
        RectTransform _tip = m_tip.rectTransform;
        m_tip.enabled = true;
        _tip.anchoredPosition = _to;
        _tip.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg);

        // 화살촉과 선이 겹치는 지점
        m_start = _from;
        m_end = _to - _dir * (_tip.rect.width * .6f);
        SetVerticesDirty();
    }

    /// <summary>
    /// 연결선 테두리와 안쪽 표시
    /// </summary>
    /// <param name="argMesh">UI 메시 버퍼</param>
    protected override void OnPopulateMesh(VertexHelper argMesh)
    {
        argMesh.Clear();
        if (m_tip == null || !m_tip.enabled) return;
        Draw(argMesh, 4.5f, new Color(.12f, .08f, .06f, .84f));
        Draw(argMesh, 2.3f, color);
    }

    /// <summary>
    /// 이차 베지어 곡선 그리기
    /// </summary>
    /// <param name="argMesh">UI 메시 버퍼</param>
    /// <param name="argWidth">화살표 선의 절반 너비</param>
    /// <param name="argColor">표시 색상</param>
    private void Draw(VertexHelper argMesh, float argWidth, Color argColor)
    {
        // 곡선 양 끝의 좌표 차이
        Vector2 _diff = m_end - m_start;

        // 곡선을 32구간으로 나눠 양쪽 정점 연결
        for (int _i = 0; _i <= 32; _i++)
        {
            // 곡선의 현재 점과 좌우 폭
            float _t = _i / 32f;
            Vector2 _point = Vector2.Lerp(m_start, m_end, _t) + 2f * _t * (1f - _t) * m_offset;
            Vector2 _side = Vector2.Perpendicular((_diff + (2f - 4f * _t) * m_offset).normalized) * argWidth;
            int _index = argMesh.currentVertCount;
            argMesh.AddVert(_point + _side, argColor, Vector2.zero);
            argMesh.AddVert(_point - _side, argColor, Vector2.zero);
            if (_i == 0) continue;
            argMesh.AddTriangle(_index - 2, _index, _index - 1);
            argMesh.AddTriangle(_index - 1, _index, _index + 1);
        }
    }
}
