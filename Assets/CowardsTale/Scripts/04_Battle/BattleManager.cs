using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 전투 유닛 생성 , 행동 예약과 연출 순서 관리
/// </summary>
public class BattleManager : MonoBehaviour
{
    /// <summary>
    /// 적 스킬 , 비어 있으면 기본 공격
    /// </summary>
    [SerializeField] private SkillData m_enemySkill;

    /// <summary>
    /// 전투 행동 연출
    /// </summary>
    [SerializeField] private BattleClashView m_clashView;

    /// <summary>
    /// 플레이어 시작 체력
    /// </summary>
    [Header("플레이어")]
    [SerializeField, Min(1)] private int m_playerHp = 75;

    /// <summary>
    /// 스킬 사용 마나
    /// </summary>
    [SerializeField, Min(1)] private int m_playerMana = 12;

    /// <summary>
    /// 무기 공격 목록
    /// </summary>
    [SerializeField] private AttackCommand[] m_attacks;

    /// <summary>
    /// 플레이어 충전 속도
    /// </summary>
    [SerializeField, Min(.1f)] private float m_playerSpeed = 20f;

    /// <summary>
    /// 플레이어 시작 충전량
    /// </summary>
    [SerializeField, Range(0f, BattleTurn.m_maxAtb)] private float m_playerAtb = 70f;

    /// <summary>
    /// 슬라임 한 마리의 체력
    /// </summary>
    [Header("새싹 슬라임")]
    [SerializeField, Min(1)] private int m_slimeHp = 40;

    /// <summary>
    /// 기본 공격 위력
    /// </summary>
    [SerializeField, Min(1)] private int m_slimePower = 8;

    /// <summary>
    /// 첫 번째와 두 번째 공격 슬롯의 초당 충전량
    /// </summary>
    [SerializeField] private Vector2 m_slotSpeed = new Vector2(8f, 6f);

    /// <summary>
    /// 슬라임별 두 슬롯의 시작 충전량
    /// </summary>
    [SerializeField] private Vector2[] m_startAtb = { new Vector2(58f, 21f), new Vector2(78f, 11f) };

    /// <summary>
    /// 기본 공격
    /// </summary>
    private readonly AttackCommand m_attack = new();

    /// <summary>
    /// 방어
    /// </summary>
    private readonly GuardCommand m_guard = new();

    /// <summary>
    /// 스킬별 재사용 명령
    /// </summary>
    private readonly Dictionary<SkillData, SkillCommand> m_skillCommands = new();

    /// <summary>
    /// 현재 진행 상태
    /// </summary>
    private BattleState m_state = BattleState.m_charging;

    /// <summary>
    /// 전투 정보
    /// </summary>
    internal BattleTurn IsTurn { get; private set; }

    /// <summary>
    /// 지정한 슬롯의 충전량
    /// </summary>
    public float IsEnemyAtb => IsTurn.IsEnemyAtb;

    /// <summary>
    /// 남은 행동 수
    /// </summary>
    public int IsRemainingActions => IsTurn.IsRemainingActions;

    /// <summary>
    /// 선택한 상대와 합이 가능한지
    /// </summary>
    public bool IsClash => IsTurn.IsClash;

    /// <summary>
    /// 행동을 선택하거나 수정할 수 있는지
    /// </summary>
    public bool IsInputReady => m_state == BattleState.m_playerInput;

    /// <summary>
    /// 마지막 연출까지 끝났는지
    /// </summary>
    public bool IsFinished => !m_clashView.IsPlaying && IsTurn.IsOver;

    /// <summary>
    /// 유닛별 체력과 슬롯별 ATB 초기화
    /// </summary>
    private void Awake()
    {
        // 적 한 마리당 슬롯 2개
        BattleSlot[] _slots = new BattleSlot[m_startAtb.Length * 2];
        float _speed = Mathf.Max(.1f, m_slotSpeed.x);
        for (int _i = 0; _i < m_startAtb.Length; _i++)
        {
            // 체력과 버프는 적마다 독립
            BattleUnit _slime = new BattleUnit(m_slimePower, 0, _speed, m_slimeHp, 0, m_clashView.IsEnemyCell(_i));
            _slots[_i * 2] = new BattleSlot(_slime, _i, m_startAtb[_i].x);
            _slots[_i * 2 + 1] = new BattleSlot(_slime, _i, m_startAtb[_i].y, m_slotSpeed.y / _speed);
        }
        // 발 위치 기준으로 시작 칸 설정
        BattleUnit _player = new BattleUnit(10, 0, m_playerSpeed, m_playerHp, m_playerMana, m_clashView.IsPlayerCell);
        IsTurn = new BattleTurn(_player, m_playerAtb, _slots);
    }

    /// <summary>
    /// 현재 전투 단계 진행
    /// </summary>
    private void Update()
    {
        if (!IsFinished) m_state.Tick(this, Time.deltaTime);
    }

    /// <summary>
    /// 플레이어 공격 대상 지정
    /// </summary>
    /// <param name="argSlot">화면에서 고른 적 슬롯</param>
    internal void Aim(BattleSlot argSlot)
    {
        if (IsInputReady && argSlot.IsOwner.IsAlive) IsTurn.Aim(argSlot);
    }

    /// <summary>
    /// 공격 목록에서 동작 확인
    /// </summary>
    /// <param name="argIndex">행 번호</param>
    /// <returns>해당 칸의 공격 정보</returns>
    public AttackCommand IsAttack(int argIndex) => m_attacks[argIndex];

    /// <summary>
    /// 목록에서 선택한 기본 공격 예약
    /// </summary>
    /// <param name="argIndex">행 번호</param>
    public void Attack(int argIndex) => m_state.Submit(this, IsAttack(argIndex));

    /// <summary>
    /// 전투 상태와 실제 캐릭터 위치를 함께 이동
    /// </summary>
    /// <param name="argStep">부호를 포함한 이동 칸 수</param>
    /// <returns>이동 성공 여부</returns>
    public bool TryMove(int argStep)
    {
        if (!IsInputReady || !IsTurn.TryMove(argStep)) return false;
        m_clashView.MovePlayer(IsTurn.IsPlayerUnit.IsCell);
        return true;
    }

    /// <summary>
    /// 기본 공격 예약
    /// </summary>
    public void Attack() => Attack(0);

    /// <summary>
    /// 방어 예약
    /// </summary>
    public void Guard() => m_state.Submit(this, m_guard);

    /// <summary>
    /// 스킬 예약
    /// </summary>
    /// <param name="argSkill">사용할 스킬</param>
    public void UseSkill(SkillData argSkill)
    {
        if (!IsInputReady || argSkill == null) return;
        if (!argSkill.IsConfigured)
        {
            Debug.LogWarning($"스킬 효과 설정을 확인해 주세요. {argSkill.name}", argSkill);
            return;
        }
        m_state.Submit(this, IsSkillCommand(argSkill));
    }

    /// <summary>
    /// 스킬에 대응하는 명령 조회
    /// </summary>
    /// <param name="argSkill">사용할 스킬</param>
    /// <returns>재사용 가능한 명령</returns>
    private SkillCommand IsSkillCommand(SkillData argSkill)
    {
        // 처음 사용하는 스킬만 생성
        if (!m_skillCommands.TryGetValue(argSkill, out SkillCommand _command))
        {
            _command = new SkillCommand(argSkill);
            m_skillCommands.Add(argSkill, _command);
        }
        return _command;
    }

    /// <summary>
    /// 예약한 행동만 실행하고 남은 칸은 다시 선택
    /// </summary>
    public void Commit()
    {
        if (!IsInputReady || IsTurn.IsCount <= IsTurn.IsExecuted) return;
        m_state = BattleState.m_resolving;
        CheckReadyUnits();
    }

    /// <summary>
    /// 연출 후 완충된 적 , 남은 예약 , 충전 순으로 처리
    /// </summary>
    internal void CheckReadyUnits()
    {
        if (m_clashView.IsPlaying || IsTurn.IsOver) return;

        // 동시에 찬 슬롯은 하나씩 실행
        BattleSlot _next = IsTurn.IsNextEnemy();
        if (_next.IsAtb >= BattleTurn.m_maxAtb)
        {
            IsTurn.Aim(_next);
            ResolveEnemyAction();
            return;
        }

        if (IsRemainingActions == 0)
        {
            if (IsTurn.IsPlayerAtb < BattleTurn.m_maxAtb)
            {
                m_state = BattleState.m_charging;
                return;
            }
            IsTurn.BeginPlayerTurn();
        }

        // 대상이 쓰러지면 미실행 예약 취소
        if (IsTurn.IsExecuted < IsTurn.IsCount)
        {
            // 방어는 별도 공격 대상 없음
            var _order = IsTurn.IsOrder(IsTurn.IsExecuted);
            if (_order.target == null || _order.target.IsOwner.IsAlive)
            {
                IsTurn.Aim(_order.target ?? _next);
                ResolvePlayerAction(_order.command);
                return;
            }
            IsTurn.UndoFrom(IsTurn.IsExecuted);
        }
        IsTurn.Aim(_next);
        m_state = BattleState.m_playerInput;
    }

    /// <summary>
    /// 예약한 플레이어 행동 한 번 정산
    /// </summary>
    /// <param name="argCommand">선택한 행동</param>
    private void ResolvePlayerAction(IBattleCommand argCommand)
    {
        // 스킬과 기본 공격은 같은 대상과 판정 경로 사용
        BattleActionResolvedEvent _result = argCommand.Execute(new BattleActionContext(IsTurn, true));
        IsTurn.FinishPlayerAction();
        Present(_result, true);
    }

    /// <summary>
    /// 완충된 적 슬롯 하나의 행동 정산
    /// </summary>
    private void ResolveEnemyAction()
    {
        m_state = BattleState.m_resolving;
        IsTurn.BeginEnemyTurn();

        // 적 스킬이 비어 있으면 기본 공격
        IBattleCommand _command = m_enemySkill != null && m_enemySkill.IsConfigured
            ? IsSkillCommand(m_enemySkill) : m_attack;
        BattleActionResolvedEvent _result = _command.Execute(new BattleActionContext(IsTurn, false));
        IsTurn.EndEnemyTurn();
        Present(_result, false);
    }

    /// <summary>
    /// 판정 결과 통지와 해당 유닛의 연출 시작
    /// </summary>
    /// <param name="argResult">행동 정산 결과</param>
    /// <param name="argPlayer">플레이어 행동 여부</param>
    private void Present(BattleActionResolvedEvent argResult, bool argPlayer)
    {
        EventBus.Publish(argResult);
        m_clashView.Play(argResult, IsTurn.IsTarget.IsEnemyIndex, argPlayer);
    }
}
