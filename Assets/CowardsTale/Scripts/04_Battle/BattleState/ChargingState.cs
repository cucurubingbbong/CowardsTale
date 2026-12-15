/// <summary>
/// ATB 충전 상태
/// </summary>
public class ChargingState : BattleState
{
    /// <summary>
    /// ATB 충전과 행동 순서 확인
    /// </summary>
    /// <param name="argBattle">진행 중인 전투</param>
    /// <param name="argDeltaTime">충전 시간(초)</param>
    public override void Tick(BattleManager argBattle, float argDeltaTime)
    {
        argBattle.IsTurn.Charge(argDeltaTime);
        argBattle.CheckReadyUnits();
    }
}
