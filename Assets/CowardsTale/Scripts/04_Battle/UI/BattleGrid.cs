using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 전투 지도 표시와 유닛 선택
/// </summary>
[RequireComponent(typeof(Image))]
public sealed class BattleGrid : MonoBehaviour, IPointerClickHandler, IPointerMoveHandler, IPointerExitHandler
{
    /// <summary>
    /// 지도에서 누른 생존 유닛
    /// </summary>
    public event Action<BattleUnit> Selected;

    /// <summary>
    /// 전장 가로와 세로 칸 수
    /// </summary>
    private static readonly Vector2 m_gridSize = new Vector2(13f, 9f);

    /// <summary>
    /// 전투 지도 , 가운데 칸이 원점
    /// </summary>
    private RectTransform IsRect => (RectTransform)transform;

    /// <summary>
    /// 가로 13칸 , 세로 9칸의 한 칸 크기
    /// </summary>
    private Vector2 IsStep => IsRect.rect.size / m_gridSize;

    /// <summary>
    /// 현재 전투
    /// </summary>
    private BattleTurn m_turn;

    /// <summary>
    /// 반복할 종이 한 칸
    /// </summary>
    [SerializeField] private Image m_tiles;

    /// <summary>
    /// 플레이어 말
    /// </summary>
    [SerializeField] private RectTransform m_playerMark;

    /// <summary>
    /// 적 배치 순서별 말 , 같은 적의 슬롯은 위치 공유
    /// </summary>
    [SerializeField] private RectTransform[] m_enemyMarks;

    /// <summary>
    /// 전진할 위치
    /// </summary>
    [SerializeField] private RectTransform m_forward;

    /// <summary>
    /// 후퇴할 위치
    /// </summary>
    [SerializeField] private RectTransform m_back;

    /// <summary>
    /// 대상까지 한 칸 간격으로 표시할 점
    /// </summary>
    [SerializeField] private RectTransform[] m_dots;

    /// <summary>
    /// 살펴보는 유닛의 테두리
    /// </summary>
    [SerializeField] private RectTransform m_selected;

    /// <summary>
    /// 마우스를 올린 말의 테두리
    /// </summary>
    [SerializeField] private RectTransform m_hover;

    /// <summary>
    /// 지도 크기에 맞춰 종이 한 칸씩 반복
    /// </summary>
    private void OnRectTransformDimensionsChange()
    {
        if (m_tiles == null || m_tiles.sprite == null) return;

        // 그림의 가로 세로 비율과 전장 한 칸의 비율 보정
        Vector2 _size = m_tiles.sprite.rect.size;
        float _width = IsStep.x;
        if (_width <= 0f) return;
        float _height = _width * _size.y / _size.x;
        m_tiles.pixelsPerUnitMultiplier = _size.x / (_width * m_tiles.pixelsPerUnit);
        m_tiles.rectTransform.sizeDelta = new Vector2(IsRect.rect.width, _height * m_gridSize.y);
        m_tiles.rectTransform.localScale = new Vector3(1f, IsStep.y / _height, 1f);
    }

    /// <summary>
    /// 전투 위치와 선택한 유닛 표시
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    /// <param name="argSelected">선택한 유닛 , 선택 해제 시 null</param>
    public void Repaint(BattleTurn argTurn, BattleUnit argSelected)
    {
        m_turn = argTurn;
        Mark(m_playerMark, argTurn.IsPlayerUnit);
        Mark(m_selected, argSelected);
        Mark(m_hover, null);

        // 적 하나에 말 하나
        BattleUnit _last = null;
        foreach (BattleSlot _slot in argTurn.IsSlots)
        {
            if (_last == _slot.IsOwner) continue;
            _last = _slot.IsOwner;
            Mark(m_enemyMarks[_slot.IsEnemyIndex], _last);
        }

        // 이번 턴에 이동할 수 있는 칸
        ShowMove(m_forward, 2);
        ShowMove(m_back, -2);

        // 양 끝의 말 사이에 거리 표시
        BattleUnit _enemy = argTurn.IsEnemyUnit;
        int _distance = _enemy != null && _enemy.IsAlive ? argTurn.IsDistance(_enemy) : 0;
        Vector2 _target = _distance > 0 ? Vector2.Scale(_enemy.IsCell, IsStep) : Vector2.zero;
        for (int _i = 0; _i < m_dots.Length; _i++)
        {
            // 첫 번째 점은 플레이어에서 한 칸
            RectTransform _dot = m_dots[_i];
            _dot.gameObject.SetActive(_i + 1 < _distance);
            if (!_dot.gameObject.activeSelf) continue;
            _dot.anchoredPosition = Vector2.Lerp(m_playerMark.anchoredPosition, _target, (_i + 1f) / _distance);
        }
    }

    /// <summary>
    /// 말과 테두리 위치 갱신
    /// </summary>
    /// <param name="argMark">이동할 그림</param>
    /// <param name="argUnit">기준 유닛 , 사망하거나 없으면 숨김</param>
    private void Mark(RectTransform argMark, BattleUnit argUnit)
    {
        argMark.gameObject.SetActive(argUnit != null && argUnit.IsAlive);
        if (argMark.gameObject.activeSelf) argMark.anchoredPosition = Vector2.Scale(argUnit.IsCell, IsStep);
    }

    /// <summary>
    /// 이동 가능한 칸 표시
    /// </summary>
    /// <param name="argMark">이동 칸 그림</param>
    /// <param name="argStep">가로 이동 칸 수 , 음수는 후퇴</param>
    private void ShowMove(RectTransform argMark, int argStep)
    {
        argMark.gameObject.SetActive(m_turn.IsMovable(argStep));
        argMark.anchoredPosition = m_playerMark.anchoredPosition + Vector2.right * (argStep * IsStep.x);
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
            IsRect, argEvent.position, argEvent.enterEventCamera, out Vector2 _local)) return null;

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
    public void OnPointerMove(PointerEventData argEvent) => Mark(m_hover, IsUnit(argEvent));

    /// <summary>
    /// 지도 밖에서 강조 해제
    /// </summary>
    /// <param name="argEvent">포인터 이탈 정보</param>
    public void OnPointerExit(PointerEventData argEvent) => Mark(m_hover, null);

    /// <summary>
    /// 수첩을 닫을 때 커서 표시 해제
    /// </summary>
    private void OnDisable()
    {
        if (m_hover != null) Mark(m_hover, null);
    }
}
