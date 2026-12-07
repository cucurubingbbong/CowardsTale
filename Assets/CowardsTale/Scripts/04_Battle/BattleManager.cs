using UnityEngine;

public class BattleManager : MonoBehaviour
{
    private readonly AttackCommand m_attack = new AttackCommand();
    private readonly GuardCommand m_guard = new GuardCommand();
    private readonly EnemyAttackCommand m_enemyAttack = new EnemyAttackCommand();

    private BattleState m_state = BattleState.PlayerInput;
    internal BattleTurn Turn { get; } = new BattleTurn();

    public float EnemyAtb => Turn.EnemyAtb;
    public int RemainingActions => Turn.RemainingActions;
    public bool CanClash => Turn.CanClash;
    public bool CanChoose => m_state == BattleState.PlayerInput;

    private void Update()
    {
        m_state.Tick(this, Time.deltaTime);
    }

    public void Attack() => m_state.Submit(this, m_attack);
    public void Guard() => m_state.Submit(this, m_guard);

    internal void ResolvePlayerAction(IBattleCommand command)
    {
        m_state = BattleState.Resolving;

        BattleActionResult result = command.Execute(Turn);
        Turn.FinishPlayerAction();
        EventBus.Publish(new BattleActionResolvedEvent(result));

        CheckReadyUnits();
    }

    internal void CheckReadyUnits()
    {
        if (Turn.EnemyAtb >= BattleTurn.MaxAtb)
        {
            m_state = BattleState.Resolving;

            BattleActionResult result = m_enemyAttack.Execute(Turn);
            EventBus.Publish(new BattleActionResolvedEvent(result));
        }

        if (Turn.PlayerAtb >= BattleTurn.MaxAtb) Turn.BeginPlayerTurn();

        m_state = Turn.RemainingActions > 0 ? BattleState.PlayerInput : BattleState.Charging;
    }
}