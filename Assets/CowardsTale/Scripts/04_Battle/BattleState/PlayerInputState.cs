/// <summary>
/// 입력 단계의 행동 예약
/// </summary>
public class PlayerInputState : BattleState
{
    /// <summary>
    /// 실행 전까지 다음 빈 슬롯에 저장
    /// </summary>
    /// <param name="argBattle">진행 중인 전투</param>
    /// <param name="argCommand">선택한 명령</param>
    public override void Submit(BattleManager argBattle, IBattleCommand argCommand)
    {
        argBattle.IsTurn.Reserve(argCommand);
    }
}
