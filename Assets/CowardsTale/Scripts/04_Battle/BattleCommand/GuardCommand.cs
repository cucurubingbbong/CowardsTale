public class GuardCommand : IBattleCommand
{
    public BattleActionResult Execute(BattleTurn turn)
    {
        turn.BeginGuard();
        return BattleActionResult.Guard;
    }
}