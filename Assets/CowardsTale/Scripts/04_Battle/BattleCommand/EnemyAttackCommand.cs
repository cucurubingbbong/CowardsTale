public class EnemyAttackCommand : IBattleCommand
{
    public BattleActionResult Execute(BattleTurn turn)
    {
        bool wasGuarding = turn.IsGuarding;

        turn.EndGuard();
        turn.SpendEnemyAtb();

        return wasGuarding ? BattleActionResult.GuardedEnemyAttack : BattleActionResult.EnemyAttack;
    }
}