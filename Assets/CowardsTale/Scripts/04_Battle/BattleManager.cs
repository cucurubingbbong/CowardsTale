using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 배틀 매니저
/// </summary>
public class BattleManager : MonoBehaviour
{
    /// <summary>
    /// 적 스킬
    /// </summary>
    [SerializeField] private SkillData m_enemySkill;

    private readonly AttackCommand m_attack = new();

    private readonly GuardCommand m_guard = new();

    private readonly Dictionary<SkillData, SkillCommand> m_skillCommands = new();

    // 현재 전투 진행 상태
    private BattleState m_state = BattleState.PlayerInput;

   /// <summary>
   /// 전투 정보
   /// </summary>
    internal BattleTurn Turn { get; } = new BattleTurn();
    public float EnemyAtb => Turn.EnemyAtb;

    public int RemainingActions => Turn.RemainingActions;

    public bool CanClash => Turn.CanClash;

    /// <summary>
    /// 플레이어 입력 가능상태
    /// </summary>
    public bool CanChoose => m_state == BattleState.PlayerInput;

    private void Update()
    {
        m_state.Tick(this, Time.deltaTime);
    }

    public void Attack() => m_state.Submit(this, m_attack);
    public void Guard() => m_state.Submit(this, m_guard);

    public void UseSkill(SkillData argSkill)
    {
        if (!CanChoose || argSkill == null)
            return;

        if (!argSkill.IsConfigured)
        {
            Debug.LogWarning($"스킬 효과 설정을 확인해 주세요. {argSkill.name}", argSkill);
            return;
        }

        m_state.Submit(this, GetSkillCommand(argSkill));
    }


    private SkillCommand GetSkillCommand(SkillData argSkill)
    {
        if (!m_skillCommands.TryGetValue(argSkill, out SkillCommand _command))
        {
            _command = new SkillCommand(argSkill);
            m_skillCommands.Add(argSkill, _command);
        }

        return _command;
    }

    internal void ResolvePlayerAction(IBattleCommand argCommand)
    {
        m_state = BattleState.Resolving;

        BattleActionContext _context = new BattleActionContext(Turn, true);
        BattleActionResolvedEvent _result = argCommand.Execute(_context);

        Turn.FinishPlayerAction();
        EventBus.Publish(_result);

        CheckReadyUnits();
    }

    internal void CheckReadyUnits()
    {
        if (Turn.EnemyAtb >= BattleTurn.MaxAtb)
            ResolveEnemyAction();

        if (Turn.PlayerAtb >= BattleTurn.MaxAtb)
            Turn.BeginPlayerTurn();

        m_state = Turn.RemainingActions > 0
            ? BattleState.PlayerInput
            : BattleState.Charging;
    }

    private void ResolveEnemyAction()
    {
        m_state = BattleState.Resolving;
        Turn.BeginEnemyTurn();

        IBattleCommand _command = m_attack;

        if (m_enemySkill != null && m_enemySkill.IsConfigured) _command = GetSkillCommand(m_enemySkill);

        BattleActionContext _context = new BattleActionContext(Turn, false);
        BattleActionResolvedEvent _result = _command.Execute(_context);

        Turn.EndEnemyTurn();
        EventBus.Publish(_result);
    }
}