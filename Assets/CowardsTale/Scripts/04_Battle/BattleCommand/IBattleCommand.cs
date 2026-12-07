public interface IBattleCommand
{
    BattleActionResult Execute(BattleTurn turn);
}