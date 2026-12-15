using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 플레이어와 지정한 공격 슬롯을 잇는 곡선 화살표
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class BattleLink : MaskableGraphic
{
    /// <summary>
    /// 시작점과 끝점 사이에서 들어 올릴 높이
    /// </summary>
    [SerializeField] private float m_lift = 140f;

    /// <summary>
    /// 플레이어 쪽 시작점
    /// </summary>
    private Vector2 m_start;

    /// <summary>
    /// 적 슬롯 쪽 끝점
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
        if (_from == m_start && _to == m_end) return;
        m_start = _from;
        m_end = _to;
        SetVerticesDirty();
    }

    /// <summary>
    /// 가장자리와 중심선을 같은 경로로 표시
    /// </summary>
    /// <param name="argMesh">UI 메시 버퍼</param>
    protected override void OnPopulateMesh(VertexHelper argMesh)
    {
        argMesh.Clear();
        if ((m_end - m_start).sqrMagnitude < 1600f) return;
        Draw(argMesh, 4.5f, new Color(.12f, .08f, .06f, .84f));
        Draw(argMesh, 2.3f, color);
    }

    /// <summary>
    /// 이차 베지어 곡선의 접선에 수직으로 두께 적용
    /// </summary>
    /// <param name="argMesh">UI 메시 버퍼</param>
    /// <param name="argWidth">화살표 선의 절반 너비</param>
    /// <param name="argColor">표시 색상</param>
    private void Draw(VertexHelper argMesh, float argWidth, Color argColor)
    {
        // 거리가 가까우면 곡선 높이도 축소
        Vector2 _diff = m_end - m_start;
        Vector2 _offset = Vector2.up * Mathf.Min(m_lift, _diff.magnitude * .45f);
        Vector2 _dir = (_diff - _offset * 2f).normalized;
        Vector2 _end = m_end - _dir * 18f;
        for (int _i = 0; _i <= 32; _i++)
        {
            // 곡선의 현재 점과 좌우 폭
            float _t = _i / 32f;
            Vector2 _point = Vector2.Lerp(m_start, _end, _t) + 2f * _t * (1f - _t) * _offset;
            Vector2 _side = Vector2.Perpendicular((_diff + (2f - 4f * _t) * _offset).normalized) * argWidth;
            int _index = argMesh.currentVertCount;
            argMesh.AddVert(_point + _side, argColor, Vector2.zero);
            argMesh.AddVert(_point - _side, argColor, Vector2.zero);
            if (_i == 0) continue;
            argMesh.AddTriangle(_index - 2, _index, _index - 1);
            argMesh.AddTriangle(_index - 1, _index, _index + 1);
        }
        // 화살촉
        int _tip = argMesh.currentVertCount;
        Vector2 _wing = Vector2.Perpendicular(_dir) * (6f + argWidth * 1.5f);
        argMesh.AddVert(_end + _wing, argColor, Vector2.zero);
        argMesh.AddVert(m_end + _dir * argWidth, argColor, Vector2.zero);
        argMesh.AddVert(_end - _wing, argColor, Vector2.zero);
        argMesh.AddTriangle(_tip, _tip + 1, _tip + 2);
    }
}
