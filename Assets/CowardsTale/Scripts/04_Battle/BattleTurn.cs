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
    public const float MaxAtb = 100f;

    /// <summary>
    /// 적 행동 직전 합이 가능한 충전량
    /// </summary>
    public const float ClashStart = 90f;

    /// <summary>
    /// 한 턴에 예약할 수 있는 행동 수
    /// </summary>
    public const int ActionsPerTurn = 3;

    /// <summary>
    /// 플레이어 행동당 적 슬롯 충전량
    /// </summary>
    private const float m_atbPerAction = 10f;

    /// <summary>
    /// 시전 순서대로 저장한 행동과 대상, 방어는 대상 없음
    /// </summary>
    private readonly (IBattleCommand command, BattleSlot target)[] m_orders =
        new (IBattleCommand, BattleSlot)[ActionsPerTurn];

    /// <summary>
    /// 프레임별 충전과 판정에 사용하는 내부 배열
    /// </summary>
    private readonly BattleSlot[] m_slots;

    /// <summary>
    /// 적의 모든 공격 슬롯
    /// </summary>
    public IReadOnlyList<BattleSlot> IsSlots { get; }

    /// <summary>
    /// 플레이어
    /// </summary>
    public BattleUnit Player { get; }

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
            int _mana = Player.IsMana;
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
    public BattleUnit Enemy => IsTarget?.IsOwner;

    /// <summary>
    /// 플레이어 충전량, 행동 선택 중에는 완충 유지
    /// </summary>
    public float PlayerAtb { get; private set; }

    /// <summary>
    /// 선택한 적 슬롯의 충전량
    /// </summary>
    public float EnemyAtb => IsTarget?.IsAtb ?? 0f;

    /// <summary>
    /// 합 가능 구간인지
    /// </summary>
    public bool CanClash => EnemyAtb >= ClashStart && EnemyAtb < MaxAtb;

    /// <summary>
    /// 플레이어가 행동권을 얻은 횟수
    /// </summary>
    public int IsRound { get; private set; }

    /// <summary>
    /// 이번 턴에서 아직 실행하지 않은 행동 수
    /// </summary>
    public int RemainingActions { get; private set; }

    /// <summary>
    /// 이미 실행한 슬롯 수
    /// </summary>
    public int IsExecuted => ActionsPerTurn - RemainingActions;

    /// <summary>
    /// 실행한 슬롯을 포함한 예약 수
    /// </summary>
    public int IsCount { get; private set; }

    /// <summary>
    /// 플레이어 또는 적 전원이 쓰러졌는지
    /// </summary>
    public bool IsOver => !Player.IsAlive || IsNextEnemy() == null;

    /// <summary>
    /// 유닛과 슬롯 연결
    /// </summary>
    /// <param name="argPlayer">플레이어</param>
    /// <param name="argPlayerAtb">플레이어 시작 충전량</param>
    /// <param name="argSlots">적 행동 슬롯, 배치 순서</param>
    public BattleTurn(BattleUnit argPlayer, float argPlayerAtb, BattleSlot[] argSlots)
    {
        Player = argPlayer;
        PlayerAtb = Mathf.Clamp(argPlayerAtb, 0f, MaxAtb);
        m_slots = (BattleSlot[])argSlots.Clone();
        IsSlots = Array.AsReadOnly(m_slots);
        IsTarget = IsNextEnemy();
    }

    /// <summary>
    /// 기존 단일 적 전투 초기화
    /// </summary>
    /// <param name="argPlayer">플레이어</param>
    /// <param name="argEnemy">상대 유닛</param>
    public BattleTurn(BattleUnit argPlayer, BattleUnit argEnemy)
        : this(argPlayer, MaxAtb, new[] { new BattleSlot(argEnemy, 0, 70) })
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
    /// <returns>동률은 배치 순서 우선, 전멸 시 null</returns>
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
        if (RemainingActions > 0 || IsOver) return;

        // 플레이어와 모든 생존 슬롯에 같은 시간 적용
        float _speed = Mathf.Max(.01f, Player.ChargeSpeed);
        float _untilPlayer = (MaxAtb - PlayerAtb) / _speed;
        float _step = Mathf.Min(argDeltaTime, _untilPlayer);
        foreach (BattleSlot _slot in m_slots)
            if (_slot.IsOwner.IsAlive) _step = Mathf.Min(_step, _slot.IsTimeLeft);

        PlayerAtb = _step >= _untilPlayer ? MaxAtb : PlayerAtb + _step * _speed;
        foreach (BattleSlot _slot in m_slots)
            if (_slot.IsOwner.IsAlive) _slot.Charge(_step >= _slot.IsTimeLeft ? MaxAtb : _step * _slot.IsSpeed);
    }

    /// <summary>
    /// 완충 시 한 번만 행동 슬롯 열기
    /// </summary>
    public void BeginPlayerTurn()
    {
        if (PlayerAtb < MaxAtb || RemainingActions > 0 || IsOver) return;
        IsRound++;
        IsMoved = false;
        RemainingActions = ActionsPerTurn;
        IsCount = 0;
        Array.Clear(m_orders, 0, m_orders.Length);
        Player.Buffs.BeginOwnerTurn();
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
        Vector2Int _gap = argTarget.IsCell - Player.IsCell;
        return Math.Max(Math.Abs(_gap.x), Math.Abs(_gap.y));
    }

    /// <summary>
    /// 아군 영역 내 무료 이동 가능 여부
    /// </summary>
    /// <param name="argStep">부호를 포함한 가로 이동 칸 수</param>
    /// <returns>빈 행동권이 있고 턴 중 처음 이동하는지</returns>
    public bool IsMovable(int argStep)
    {
        if (IsMoved || IsCount != IsExecuted || RemainingActions == 0 || Math.Abs(argStep) != 2) return false;
        // 아군은 중앙 왼쪽 여섯 칸
        int _x = Player.IsCell.x + argStep;
        return _x >= -6 && _x < 0;
    }

    /// <summary>
    /// 예약이 비어 있을 때 턴마다 한 번 무료 이동
    /// </summary>
    /// <param name="argStep">가로 이동 칸 수, 양수는 전진</param>
    /// <returns>아군 영역 안에서 이동했는지</returns>
    internal bool TryMove(int argStep)
    {
        if (!IsMovable(argStep)) return false;
        Player.Move(Player.IsCell + Vector2Int.right * argStep);
        IsMoved = true;
        return true;
    }

    /// <summary>
    /// 공격과 스킬이 닿는 거리인지
    /// </summary>
    /// <param name="argRange">최대 사거리, 0은 제한 없음</param>
    /// <returns>대상이 살아 있고 사거리 안인지</returns>
    public bool IsInRange(int argRange)
    {
        return Enemy != null && Enemy.IsAlive && (argRange == 0 || IsDistance(Enemy) <= argRange);
    }

    /// <summary>
    /// 다음 빈 슬롯에 행동 예약
    /// </summary>
    /// <param name="argCommand">공격, 방어 또는 스킬</param>
    internal void Reserve(IBattleCommand argCommand)
    {
        if (RemainingActions == 0 || IsCount == ActionsPerTurn) return;
        // 방어는 자신에게 적용
        bool _guard = argCommand is GuardCommand;
        // 소모하지 않은 방어를 겹쳐 예약하지 않도록 제한
        if (_guard)
        {
            if (Player.IsGuarding) return;
            for (int _i = IsExecuted; _i < IsCount; _i++)
                if (m_orders[_i].command is GuardCommand) return;
        }
        if (argCommand is AttackCommand _attack && !IsInRange(_attack.IsRange)) return;
        if (argCommand is SkillCommand _skill
            && (!IsInRange(_skill.IsSkill.IsRange) || IsFreeMana < _skill.IsSkill.IsManaCost)) return;
        m_orders[IsCount++] = (argCommand, _guard ? null : IsTarget);
    }

    /// <summary>
    /// 예약한 행동 조회
    /// </summary>
    /// <param name="argIndex">플레이어 슬롯 번호, 0부터 시작</param>
    /// <returns>명령과 적 슬롯, 미예약이면 둘 다 null</returns>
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
    /// 앞선 예약의 합과 적 행동을 반영한 다음 공격 예고
    /// </summary>
    /// <param name="argSlot">예고할 적 슬롯</param>
    /// <returns>다음 예약 시점의 예상 ATB</returns>
    public float IsForecast(BattleSlot argSlot)
    {
        // 사망 시 남은 예약은 실행 전에 재지정
        float _atb = argSlot.IsAtb;
        for (int _i = IsExecuted; _i < IsCount; _i++)
        {
            if (m_orders[_i].target == argSlot && _atb >= ClashStart) _atb = 0f;
            _atb += IsCharge(m_orders[_i].command);
            if (_atb >= MaxAtb) _atb = 0f;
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
        return argCommand is AttackCommand _attack ? _attack.IsCharge : m_atbPerAction;
    }

    /// <summary>
    /// 행동 1회 소비, 모든 생존 슬롯 충전
    /// </summary>
    public void FinishPlayerAction()
    {
        if (RemainingActions == 0) return;
        // 방어와 다단 공격도 슬롯 하나로 처리
        IBattleCommand _command = m_orders[IsExecuted].command;
        if (_command is SkillCommand _skill) Player.SpendMana(_skill.IsSkill.IsManaCost);
        RemainingActions--;
        foreach (BattleSlot _slot in m_slots)
            if (_slot.IsOwner.IsAlive) _slot.Charge(IsCharge(_command));

        if (RemainingActions != 0) return;
        PlayerAtb = 0f;
        Player.Buffs.EndOwnerTurn();
    }

    /// <summary>
    /// 해당 슬롯의 행동권만 소비하고 적 턴 시작
    /// </summary>
    public void BeginEnemyTurn()
    {
        IsTarget.Consume();
        Enemy.Buffs.BeginOwnerTurn();
    }

    /// <summary>
    /// 적 턴 종료
    /// </summary>
    public void EndEnemyTurn() => Enemy.Buffs.EndOwnerTurn();
}
