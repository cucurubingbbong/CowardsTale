using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 전투 지도 표시와 유닛 선택
/// </summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class BattleGrid : MaskableGraphic, IPointerClickHandler, IPointerMoveHandler, IPointerExitHandler
{
    /// <summary>
    /// 지도에서 누른 생존 유닛
    /// </summary>
    public event Action<BattleUnit> Selected;

    /// <summary>
    /// 현재 살펴보는 유닛
    /// </summary>
    private BattleUnit m_selected;

    /// <summary>
    /// 마우스가 가리키는 유닛
    /// </summary>
    private BattleUnit m_pointed;

    /// <summary>
    /// 가로 13칸 , 세로 9칸의 한 칸 크기
    /// </summary>
    private Vector2 IsStep => rectTransform.rect.size / new Vector2(13f, 9f);

    /// <summary>
    /// 그릴 전투 정보
    /// </summary>
    private BattleTurn m_turn;

    /// <summary>
    /// 격자 선 색상
    /// </summary>
    [SerializeField] private Color m_line;

    /// <summary>
    /// 플레이어 위치와 이동 범위
    /// </summary>
    [SerializeField] private Color m_player;

    /// <summary>
    /// 적 위치
    /// </summary>
    [SerializeField] private Color m_enemy;

    /// <summary>
    /// 전투 정보와 선택한 상대 반영
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    /// <param name="argSelected">지도에 테두리를 그릴 유닛</param>
    public void Repaint(BattleTurn argTurn, BattleUnit argSelected)
    {
        m_turn = argTurn;
        m_selected = argSelected;
        SetVerticesDirty();
    }

    /// <summary>
    /// 마우스와 가장 가까운 유닛 확인
    /// </summary>
    /// <param name="argEvent">화면 좌표와 캔버스 카메라</param>
    /// <returns>중심에서 0.9칸 안에 있는 유닛 , 빈칸이면 null</returns>
    private BattleUnit IsUnit(PointerEventData argEvent)
    {
        // 지도 중심 기준 로컬 좌표
        if (m_turn == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, argEvent.position, argEvent.enterEventCamera, out Vector2 _local)) return null;

        // 한 칸 크기 기준으로 좌표 변환
        Vector2 _point = _local / IsStep;
        BattleUnit _unit = m_turn.IsPlayerUnit;
        float _distance = (_point - _unit.IsCell).sqrMagnitude;
        for (int _i = 0; _i < m_turn.IsSlots.Count; _i++)
        {
            // 같은 적의 두 슬롯은 한 위치 공유
            BattleUnit _enemy = m_turn.IsSlots[_i].IsOwner;
            if (!_enemy.IsAlive || _enemy == _unit) continue;
            float _gap = (_point - _enemy.IsCell).sqrMagnitude;
            if (_gap >= _distance) continue;
            _unit = _enemy;
            _distance = _gap;
        }
        return _distance < .81f && _unit.IsAlive ? _unit : null;
    }

    /// <summary>
    /// 왼쪽 클릭으로 유닛 선택
    /// </summary>
    /// <param name="argEvent">지도 클릭 위치</param>
    public void OnPointerClick(PointerEventData argEvent)
    {
        if (argEvent.button != PointerEventData.InputButton.Left) return;
        // 빈칸은 선택 유지
        BattleUnit _unit = IsUnit(argEvent);
        if (_unit != null) Selected?.Invoke(_unit);
    }

    /// <summary>
    /// 커서 아래의 말 강조
    /// </summary>
    /// <param name="argEvent">지도 위 커서 위치</param>
    public void OnPointerMove(PointerEventData argEvent)
    {
        // 가리키는 말이 바뀔 때만 다시 그리기
        BattleUnit _unit = IsUnit(argEvent);
        if (m_pointed == _unit) return;
        m_pointed = _unit;
        SetVerticesDirty();
    }

    /// <summary>
    /// 지도 밖에서 강조 해제
    /// </summary>
    /// <param name="argEvent">포인터 이탈 정보</param>
    public void OnPointerExit(PointerEventData argEvent)
    {
        m_pointed = null;
        SetVerticesDirty();
    }

    /// <summary>
    /// 수첩을 닫을 때 커서 위치 초기화
    /// </summary>
    protected override void OnDisable()
    {
        m_pointed = null;
        base.OnDisable();
    }

    /// <summary>
    /// 전장 XZ 좌표를 13×9 격자에 표시
    /// </summary>
    /// <param name="argMesh">캔버스 정점 버퍼</param>
    protected override void OnPopulateMesh(VertexHelper argMesh)
    {
        argMesh.Clear();
        // 지도 가운데 칸이 전장 원점
        Vector2 _size = rectTransform.rect.size;
        Vector2 _step = IsStep;
        Draw(argMesh, Vector2.zero, _size, color);
        for (int _x = 0; _x <= 13; _x++)
            Draw(argMesh, Vector2.right * (_x - 6.5f) * _step.x, new Vector2(1f, _size.y), m_line);
        for (int _y = 0; _y <= 9; _y++)
            Draw(argMesh, Vector2.up * (_y - 4.5f) * _step.y, new Vector2(_size.x, 1f), m_line);
        if (m_turn == null) return;

        // 이동할 수 있는 칸은 옅은 초록색
        Vector2 _player = Vector2.Scale(m_turn.IsPlayerUnit.IsCell, _step);
        if (!m_turn.IsMoved && m_turn.IsCount == m_turn.IsExecuted)
        {
            for (int _direction = -2; _direction <= 2; _direction += 4)
            {
                if (!m_turn.IsMovable(_direction)) continue;
                Draw(argMesh, _player + Vector2.right * (_direction * _step.x), _step - Vector2.one,
                    Color.Lerp(color, m_player, .48f));
            }
        }
        // 거리 한 칸마다 점 하나, 양 끝은 유닛 표시
        Color _ink = m_line;
        _ink.a = 1f;
        if (m_turn.IsEnemyUnit != null)
        {
            // 현재 선택한 적까지의 전장 거리
            int _distance = m_turn.IsDistance(m_turn.IsEnemyUnit);
            Vector2 _target = Vector2.Scale(m_turn.IsEnemyUnit.IsCell, _step);
            for (int _i = 1; _i < _distance; _i++)
                Draw(argMesh, Vector2.Lerp(_player, _target, (float)_i / _distance), Vector2.one * 3.5f, _ink);
        }
        DrawUnit(argMesh, m_turn.IsPlayerUnit, m_player, _ink);

        // 같은 유닛의 슬롯은 한 번만 표시
        BattleUnit _last = null;
        foreach (BattleSlot _slot in m_turn.IsSlots)
        {
            if (_last == _slot.IsOwner || !_slot.IsOwner.IsAlive) continue;
            _last = _slot.IsOwner;
            DrawUnit(argMesh, _last, m_enemy, _ink);
        }
    }

    /// <summary>
    /// 선택 테두리 표시 , 마우스를 올리면 노란색
    /// </summary>
    /// <param name="argMesh">캔버스 정점 버퍼</param>
    /// <param name="argUnit">지도에 표시할 유닛</param>
    /// <param name="argColor">진영 색상</param>
    /// <param name="argInk">테두리 색상</param>
    private void DrawUnit(VertexHelper argMesh, BattleUnit argUnit, Color argColor, Color argInk)
    {
        // 바깥 테두리와 말 사이의 종이 여백
        Vector2 _step = IsStep;
        Vector2 _point = Vector2.Scale(argUnit.IsCell, _step);
        if (argUnit == m_selected || argUnit == m_pointed)
        {
            Draw(argMesh, _point, _step + Vector2.one * 9f, argInk);
            Draw(argMesh, _point, _step + Vector2.one * 6f, argUnit == m_pointed ? new Color32(255, 204, 101, 255) : color);
        }
        Draw(argMesh, _point, _step, argInk);
        Draw(argMesh, _point, _step - Vector2.one * 3f, argColor);
    }

    /// <summary>
    /// 칸 또는 구분선 그리기
    /// </summary>
    /// <param name="argMesh">캔버스 정점 버퍼</param>
    /// <param name="argCenter">격자 안의 중심 좌표</param>
    /// <param name="argSize">가로 세로 크기</param>
    /// <param name="argColor">표시 색상</param>
    private void Draw(VertexHelper argMesh, Vector2 argCenter, Vector2 argSize, Color argColor)
    {
        // 왼쪽 아래부터 시계 방향
        int _start = argMesh.currentVertCount;
        Vector2 _min = argCenter - argSize * .5f;
        Vector2 _max = argCenter + argSize * .5f;
        argMesh.AddVert(_min, argColor, Vector2.zero);
        argMesh.AddVert(new Vector2(_min.x, _max.y), argColor, Vector2.zero);
        argMesh.AddVert(_max, argColor, Vector2.zero);
        argMesh.AddVert(new Vector2(_max.x, _min.y), argColor, Vector2.zero);
        argMesh.AddTriangle(_start, _start + 1, _start + 2);
        argMesh.AddTriangle(_start, _start + 2, _start + 3);
    }
}
