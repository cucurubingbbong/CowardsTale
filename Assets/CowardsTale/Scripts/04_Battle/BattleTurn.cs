using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 플레이어 행동 순서와 적 슬롯별 ATB 관리
/// </summary>
public sealed class BattleTurn
{
    /// <summary>
    /// 행동권을 얻는 충전량
    /// </summary>
    public const float m_maxAtb = 100f;

    /// <summary>
    /// 적 행동 직전 합이 가능한 충전량
    /// </summary>
    public const float m_clashStart = 90f;

    /// <summary>
    /// 한 턴에 예약할 수 있는 행동 수
    /// </summary>
    public const int m_actionsPerTurn = 3;

    /// <summary>
    /// 플레이어 행동당 적 슬롯 충전량
    /// </summary>
    private const float m_atbPerAction = 10f;

    /// <summary>
    /// 예약한 행동과 대상 슬롯 , 방어는 대상 없음
    /// </summary>
    private readonly (IBattleCommand command, BattleSlot target)[] m_orders =
        new (IBattleCommand, BattleSlot)[m_actionsPerTurn];

    /// <summary>
    /// 충전과 판정에 쓰는 적 슬롯
    /// </summary>
    private readonly BattleSlot[] m_slots;

    /// <summary>
    /// 적의 모든 공격 슬롯
    /// </summary>
    public IReadOnlyList<BattleSlot> IsSlots { get; }

    /// <summary>
    /// 플레이어
    /// </summary>
    public BattleUnit IsPlayerUnit { get; }

    /// <summary>
    /// 이번 턴의 거리 조절 여부
    /// </summary>
    public bool IsMoved { get; private set; }

    /// <summary>
    /// 예약 후 사용할 수 있는 마나
    /// </summary>
    public int IsFreeMana
    {
        get
        {
            // 실행 전 취소한 스킬은 자동으로 제외
            int _mana = IsPlayerUnit.IsMana;
            for (int _i = IsExecuted; _i < IsCount; _i++)
                if (m_orders[_i].command is SkillCommand _skill)
                    _mana -= _skill.IsSkill.IsManaCost;

            return _mana;
        }
    }

    /// <summary>
    /// 이번에 판정할 적 슬롯
    /// </summary>
    public BattleSlot IsTarget { get; private set; }

    /// <summary>
    /// 이번 행동의 상대
    /// </summary>
    public BattleUnit IsEnemyUnit => IsTarget?.IsOwner;

    /// <summary>
    /// 플레이어 ATB , 입력 중에는 완충 유지
    /// </summary>
    public float IsPlayerAtb { get; private set; }

    /// <summary>
    /// 선택한 적 슬롯의 충전량
    /// </summary>
    public float IsEnemyAtb => IsTarget?.IsAtb ?? 0f;

    /// <summary>
    /// 합 가능 구간인지
    /// </summary>
    public bool IsClash => IsEnemyAtb >= m_clashStart && IsEnemyAtb < m_maxAtb;

    /// <summary>
    /// 플레이어가 행동권을 얻은 횟수
    /// </summary>
    public int IsRound { get; private set; }

    /// <summary>
    /// 이번 턴에서 아직 실행하지 않은 행동 수
    /// </summary>
    public int IsRemainingActions { get; private set; }

    /// <summary>
    /// 이미 실행한 슬롯 수
    /// </summary>
    public int IsExecuted => m_actionsPerTurn - IsRemainingActions;

    /// <summary>
    /// 실행한 슬롯을 포함한 예약 수
    /// </summary>
    public int IsCount { get; private set; }

    /// <summary>
    /// 플레이어 또는 적 전원이 쓰러졌는지
    /// </summary>
    public bool IsOver => !IsPlayerUnit.IsAlive || IsNextEnemy() == null;

    /// <summary>
    /// 유닛과 슬롯 연결
    /// </summary>
    /// <param name="argPlayer">플레이어</param>
    /// <param name="argPlayerAtb">플레이어 시작 충전량</param>
    /// <param name="argSlots">적 행동 슬롯 , 배치 순서</param>
    public BattleTurn(BattleUnit argPlayer, float argPlayerAtb, BattleSlot[] argSlots)
    {
        IsPlayerUnit = argPlayer;
        IsPlayerAtb = Mathf.Clamp(argPlayerAtb, 0f, m_maxAtb);
        m_slots = (BattleSlot[])argSlots.Clone();
        IsSlots = Array.AsReadOnly(m_slots);
        IsTarget = IsNextEnemy();
    }

    /// <summary>
    /// 행동 예측용 전투 상태 복사 , 같은 적의 슬롯은 체력과 버프 공유
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    internal BattleTurn(BattleTurn argTurn)
    {
        IsPlayerUnit = new BattleUnit(argTurn.IsPlayerUnit);
        IsPlayerAtb = argTurn.IsPlayerAtb;
        IsRound = argTurn.IsRound;
        IsRemainingActions = argTurn.IsRemainingActions;
        IsMoved = argTurn.IsMoved;

        // 적 한 마리당 한 번만 복사
        var _enemies = new Dictionary<BattleUnit, BattleUnit>();
        m_slots = new BattleSlot[argTurn.m_slots.Length];
        for (int _i = 0; _i < m_slots.Length; _i++)
        {
            // 슬롯마다 충전량과 속도는 별도
            BattleSlot _slot = argTurn.m_slots[_i];
            if (!_enemies.TryGetValue(_slot.IsOwner, out BattleUnit _enemy))
            {
                _enemy = new BattleUnit(_slot.IsOwner);
                _enemies.Add(_slot.IsOwner, _enemy);
            }
            m_slots[_i] = new BattleSlot(_slot, _enemy);
            if (_slot == argTurn.IsTarget) IsTarget = m_slots[_i];
        }
        IsSlots = Array.AsReadOnly(m_slots);

        // 예약한 대상도 복사한 슬롯으로 교체 , 방어는 대상 없음
        IsCount = argTurn.IsCount;
        for (int _i = IsExecuted; _i < IsCount; _i++)
        {
            // 실행 전인 행동만 복사
            var _order = argTurn.m_orders[_i];
            BattleSlot _target = _order.target == null ? null : m_slots[Array.IndexOf(argTurn.m_slots, _order.target)];
            m_orders[_i] = (_order.command, _target);
        }
    }

    /// <summary>
    /// 기존 단일 적 전투 초기화
    /// </summary>
    /// <param name="argPlayer">플레이어</param>
    /// <param name="argEnemy">상대 유닛</param>
    public BattleTurn(BattleUnit argPlayer, BattleUnit argEnemy)
        : this(argPlayer, m_maxAtb, new[] { new BattleSlot(argEnemy, 0, 70) })
    {
        BeginPlayerTurn();
    }

    /// <summary>
    /// 기본 단일 적 전투 초기화
    /// </summary>
    public BattleTurn() : this(new BattleUnit(10, 0, 15f), new BattleUnit(10, 0, 10f)) { }

    /// <summary>
    /// 살아 있는 적 중 충전량이 가장 높은 슬롯
    /// </summary>
    /// <returns>동률은 배치 순서 우선 , 전멸 시 null</returns>
    public BattleSlot IsNextEnemy()
    {
        // 이미 충전된 슬롯은 한 번에 하나씩 소비
        BattleSlot _next = null;
        foreach (BattleSlot _slot in m_slots)
        {
            if (!_slot.IsOwner.IsAlive) continue;
            if (_next == null || _slot.IsAtb > _next.IsAtb) _next = _slot;
        }
        return _next;
    }

    /// <summary>
    /// 가장 빠른 행동 시점까지만 전체 ATB 충전
    /// </summary>
    /// <param name="argDeltaTime">이번 프레임 경과 시간(초)</param>
    public void Charge(float argDeltaTime)
    {
        if (IsRemainingActions > 0 || IsOver) return;

        // 플레이어와 모든 생존 슬롯에 같은 시간 적용
        float _speed = Mathf.Max(.01f, IsPlayerUnit.IsChargeSpeed);
        float _untilPlayer = (m_maxAtb - IsPlayerAtb) / _speed;
        float _step = Mathf.Min(argDeltaTime, _untilPlayer);
        foreach (BattleSlot _slot in m_slots)
            if (_slot.IsOwner.IsAlive) _step = Mathf.Min(_step, _slot.IsTimeLeft);

        IsPlayerAtb = _step >= _untilPlayer ? m_maxAtb : IsPlayerAtb + _step * _speed;
        // 생존한 적 슬롯만 같은 시간만큼 충전
        foreach (BattleSlot _slot in m_slots)
            if (_slot.IsOwner.IsAlive) _slot.Charge(_step >= _slot.IsTimeLeft ? m_maxAtb : _step * _slot.IsSpeed);
    }

    /// <summary>
    /// 완충 시 한 번만 행동 슬롯 열기
    /// </summary>
    public void BeginPlayerTurn()
    {
        if (IsPlayerAtb < m_maxAtb || IsRemainingActions > 0 || IsOver) return;
        IsRound++;
        IsMoved = false;
        IsRemainingActions = m_actionsPerTurn;
        IsCount = 0;
        Array.Clear(m_orders, 0, m_orders.Length);
        IsPlayerUnit.IsBuffs.BeginOwnerTurn();
    }

    /// <summary>
    /// 이번 행동을 주고받을 적 슬롯 지정
    /// </summary>
    /// <param name="argSlot">선택한 적 공격 슬롯</param>
    internal void Aim(BattleSlot argSlot) => IsTarget = argSlot;

    /// <summary>
    /// 대각선도 한 칸으로 계산한 거리
    /// </summary>
    /// <param name="argTarget">상대 유닛</param>
    /// <returns>현재 칸부터 상대까지의 이동 칸 수</returns>
    public int IsDistance(BattleUnit argTarget)
    {
        // 바닥 격자의 두 축 중 더 먼 쪽
        Vector2Int _gap = argTarget.IsCell - IsPlayerUnit.IsCell;
        return Math.Max(Math.Abs(_gap.x), Math.Abs(_gap.y));
    }

    /// <summary>
    /// 아군 영역 내 무료 이동 가능 여부
    /// </summary>
    /// <param name="argStep">부호를 포함한 가로 이동 칸 수</param>
    /// <returns>빈 행동권이 있고 턴 중 처음 이동하는지</returns>
    public bool IsMovable(int argStep)
    {
        if (IsMoved || IsCount != IsExecuted || IsRemainingActions == 0 || Math.Abs(argStep) != 2) return false;
        // 아군은 중앙 왼쪽 여섯 칸
        int _x = IsPlayerUnit.IsCell.x + argStep;
        return _x >= -6 && _x < 0;
    }

    /// <summary>
    /// 예약이 비어 있을 때 턴마다 한 번 무료 이동
    /// </summary>
    /// <param name="argStep">가로 이동 칸 수 , 양수는 전진</param>
    /// <returns>아군 영역 안에서 이동했는지</returns>
    internal bool TryMove(int argStep)
    {
        if (!IsMovable(argStep)) return false;
        IsPlayerUnit.Move(IsPlayerUnit.IsCell + Vector2Int.right * argStep);
        IsMoved = true;
        return true;
    }

    /// <summary>
    /// 공격과 스킬이 닿는 거리인지
    /// </summary>
    /// <param name="argRange">최대 사거리 , 0은 제한 없음</param>
    /// <returns>대상이 살아 있고 사거리 안인지</returns>
    public bool IsInRange(int argRange)
    {
        return IsEnemyUnit != null && IsEnemyUnit.IsAlive && (argRange == 0 || IsDistance(IsEnemyUnit) <= argRange);
    }

    /// <summary>
    /// 다음 빈 슬롯에 행동 예약
    /// </summary>
    /// <param name="argCommand">공격 , 방어 또는 스킬</param>
    internal void Reserve(IBattleCommand argCommand)
    {
        if (IsRemainingActions == 0 || IsCount == m_actionsPerTurn) return;
        // 방어는 자신에게 적용
        bool _guard = argCommand is GuardCommand;
        // 방어 중이거나 예약된 방어가 있으면 제외
        if (_guard)
        {
            if (IsPlayerUnit.IsGuarding) return;
            for (int _i = IsExecuted; _i < IsCount; _i++)
                if (m_orders[_i].command is GuardCommand) return;
        }

        // 공격 사거리와 예약 후 남은 마나 확인
        if (argCommand is AttackCommand _attack && !IsInRange(_attack.IsRange)) return;
        if (argCommand is SkillCommand _skill
            && (!IsInRange(_skill.IsSkill.IsRange) || IsFreeMana < _skill.IsSkill.IsManaCost)) return;
        m_orders[IsCount++] = (argCommand, _guard ? null : IsTarget);
    }

    /// <summary>
    /// 예약한 행동 조회
    /// </summary>
    /// <param name="argIndex">플레이어 슬롯 번호 , 0부터 시작</param>
    /// <returns>명령과 적 슬롯 , 미예약이면 둘 다 null</returns>
    public (IBattleCommand command, BattleSlot target) IsOrder(int argIndex) => m_orders[argIndex];

    /// <summary>
    /// 지정한 슬롯부터 아직 실행하지 않은 예약 취소
    /// </summary>
    /// <param name="argIndex">취소할 첫 슬롯 번호</param>
    internal void UndoFrom(int argIndex)
    {
        if (argIndex < IsExecuted || argIndex >= IsCount) return;
        Array.Clear(m_orders, argIndex, IsCount - argIndex);
        IsCount = argIndex;
    }

    /// <summary>
    /// 예약한 행동 이후의 적 ATB 계산
    /// </summary>
    /// <param name="argSlot">예고할 적 슬롯</param>
    /// <returns>다음 예약 시점의 예상 ATB</returns>
    public float IsForecast(BattleSlot argSlot)
    {
        // 합이나 적 행동으로 소모한 슬롯은 0부터 충전
        float _atb = argSlot.IsAtb;
        for (int _i = IsExecuted; _i < IsCount; _i++)
        {
            if (m_orders[_i].target == argSlot && _atb >= m_clashStart) _atb = 0f;
            _atb += IsCharge(m_orders[_i].command);
            if (_atb >= m_maxAtb) _atb = 0f;
        }
        return _atb;
    }

    /// <summary>
    /// 선택한 행동이 적에게 줄 충전량
    /// </summary>
    /// <param name="argCommand">예약한 명령</param>
    /// <returns>적 슬롯별 ATB 증가량</returns>
    public float IsCharge(IBattleCommand argCommand)
    {
        // 무기 공격만 동작별 충전량 적용
        return argCommand is AttackCommand _attack ? _attack.IsCharge : m_atbPerAction;
    }

    /// <summary>
    /// 완충된 적 우선 , 없으면 다음 예약 한 번 정산
    /// </summary>
    /// <param name="argEnemy">슬롯에 스킬이 없는 경우의 기본 공격</param>
    /// <param name="argResult">정산한 행동의 결과</param>
    /// <param name="argPlayer">플레이어 행동인지</param>
    /// <returns>행동을 실행했는지 , 대상이 쓰러지면 남은 예약 취소</returns>
    internal bool TryResolve(IBattleCommand argEnemy, out BattleActionResolvedEvent argResult, out bool argPlayer)
    {
        argResult = default;
        argPlayer = false;

        // 동시에 찬 슬롯은 하나씩 실행
        BattleSlot _next = IsNextEnemy();
        if (_next == null || !IsPlayerUnit.IsAlive) return false;
        if (_next.IsAtb >= m_maxAtb)
        {
            Aim(_next);
            BeginEnemyTurn();
            IBattleCommand _command = _next.IsCommand ?? argEnemy;
            argResult = _command.Execute(new BattleActionContext(this, false));
            EndEnemyTurn();
            return true;
        }

        if (IsExecuted >= IsCount) return false;

        // 앞선 공격으로 대상이 쓰러진 경우
        var _order = m_orders[IsExecuted];
        if (_order.target != null && !_order.target.IsOwner.IsAlive)
        {
            UndoFrom(IsExecuted);
            return false;
        }

        // 방어는 별도 공격 대상 없음
        Aim(_order.target ?? _next);
        argPlayer = true;
        argResult = _order.command.Execute(new BattleActionContext(this, true));
        FinishPlayerAction();
        return true;
    }

    /// <summary>
    /// 행동 1회 소비 , 모든 생존 슬롯 충전
    /// </summary>
    public void FinishPlayerAction()
    {
        if (IsRemainingActions == 0) return;
        // 방어와 다단 공격도 슬롯 하나로 처리
        IBattleCommand _command = m_orders[IsExecuted].command;
        if (_command is SkillCommand _skill) IsPlayerUnit.SpendMana(_skill.IsSkill.IsManaCost);
        IsRemainingActions--;
        foreach (BattleSlot _slot in m_slots)
            if (_slot.IsOwner.IsAlive) _slot.Charge(IsCharge(_command));

        if (IsRemainingActions != 0) return;
        IsPlayerAtb = 0f;
        IsPlayerUnit.IsBuffs.EndOwnerTurn();
    }

    /// <summary>
    /// 해당 슬롯의 행동권만 소비하고 적 턴 시작
    /// </summary>
    public void BeginEnemyTurn()
    {
        IsTarget.Consume();
        IsEnemyUnit.IsBuffs.BeginOwnerTurn();
    }

    /// <summary>
    /// 적 턴 종료와 해당 슬롯의 다음 스킬 준비
    /// </summary>
    public void EndEnemyTurn()
    {
        IsEnemyUnit.IsBuffs.EndOwnerTurn();
        IsTarget.Advance();
    }
}
