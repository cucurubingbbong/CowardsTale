public readonly struct BattleActionResolvedEvent
{
    public readonly BattleActionResult Result;

    public BattleActionResolvedEvent(BattleActionResult result)
    {
        Result = result;
    }
}