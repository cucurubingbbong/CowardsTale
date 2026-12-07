public class AttackCommand : IBattleCommand
{
    public BattleActionResult Execute(BattleTurn turn)
    {
        if (!turn.CanClash) return BattleActionResult.OneSidedAttack;
        turn.SpendEnemyAtb();
        return BattleActionResult.Clash;
    }
}