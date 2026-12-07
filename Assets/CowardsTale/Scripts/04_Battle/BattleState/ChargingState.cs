public class ChargingState : BattleState
{
    public override void Tick(BattleManager battle, float deltaTime)
    {
        battle.Turn.Charge(deltaTime);
        battle.CheckReadyUnits();
    }
}