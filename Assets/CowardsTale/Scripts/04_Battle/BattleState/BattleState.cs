/// <summary>
/// 전투 진행 상태
/// </summary>
public abstract class BattleState
{
    /// <summary>
    /// ATB 충전 상태
    /// </summary>
    public static readonly BattleState m_charging = new ChargingState();

    /// <summary>
    /// 플레이어 입력 대기 상태
    /// </summary>
    public static readonly BattleState m_playerInput = new PlayerInputState();

    /// <summary>
    /// 행동 처리 상태
    /// </summary>
    public static readonly BattleState m_resolving = new ResolvingState();

    /// <summary>
    /// 현재 전투 상태 갱신
    /// </summary>
    /// <param name="argBattle">진행 중인 전투</param>
    /// <param name="argDeltaTime">이전 프레임부터 지난 시간(초)</param>
    public virtual void Tick(BattleManager argBattle, float argDeltaTime) { }

    /// <summary>
    /// 플레이어 행동 요청
    /// </summary>
    /// <param name="argBattle">진행 중인 전투</param>
    /// <param name="argCommand">선택한 행동</param>
    public virtual void Submit(BattleManager argBattle, IBattleCommand argCommand) { }
}
