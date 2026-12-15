/// <summary>
/// 행동 정산과 연출이 끝날 때까지 입력과 ATB 충전 대기
/// </summary>
public class ResolvingState : BattleState
{
    /// <summary>
    /// 정산이 끝난 행동의 다음 상태 확인
    /// </summary>
    /// <param name="argBattle">현재 전투</param>
    /// <param name="argDeltaTime">프레임 경과 시간(초)</param>
    public override void Tick(BattleManager argBattle, float argDeltaTime)
    {
        argBattle.CheckReadyUnits();
    }
}
