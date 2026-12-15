/// <summary>
/// 전투 효과별 판정 결과
/// </summary>
public readonly struct BattleEffectResult
{
    /// <summary>
    /// 효과 판정 결과
    /// </summary>
    public BattleActionResult IsResult { get; }

    /// <summary>
    /// 시전자
    /// </summary>
    public BattleUnit IsActor { get; }

    /// <summary>
    /// 효과 적용 대상
    /// </summary>
    public BattleUnit IsTarget { get; }

    /// <summary>
    /// 공격 위력 또는 버프 증가량
    /// </summary>
    public int IsValue { get; }

    /// <summary>
    /// 판정 당시 대상 방어력
    /// </summary>
    public int IsTargetDefense { get; }

    /// <summary>
    /// 합에 참여한 상대의 위력
    /// </summary>
    public int IsCounterPower { get; }

    /// <summary>
    /// 양쪽 위력이 같아서 합이 무승부인지
    /// </summary>
    public bool IsClashDraw => IsResult == BattleActionResult.Clash && IsValue == IsCounterPower;

    /// <summary>
    /// 합에서 시전자가 졌는지
    /// </summary>
    public bool IsClashLost => IsResult == BattleActionResult.Clash && IsValue < IsCounterPower;

    /// <summary>
    /// 방어와 남은 체력을 반영한 실제 피해량
    /// </summary>
    public int IsDamage { get; }

    /// <summary>
    /// 사용한 스킬 효과 , 기본 행동은 null
    /// </summary>
    public SkillEffect IsSource { get; }

    /// <summary>
    /// 효과 판정 결과 초기화
    /// </summary>
    /// <param name="argResult">효과 결과 종류</param>
    /// <param name="argActor">효과를 사용한 유닛</param>
    /// <param name="argTarget">실제 적용 대상</param>
    /// <param name="argValue">공격 위력 또는 버프 증가량</param>
    /// <param name="argSource">스킬 효과 , 기본 행동은 null</param>
    /// <param name="argTargetDefense">공격 당시 대상 방어력</param>
    /// <param name="argCounterPower">합 당시 상대 공격 위력</param>
    /// <param name="argDamage">실제 피해량</param>
    public BattleEffectResult(BattleActionResult argResult, BattleUnit argActor,
        BattleUnit argTarget, int argValue = 0, SkillEffect argSource = null,
        int argTargetDefense = 0, int argCounterPower = 0, int argDamage = 0)
    {
        IsResult = argResult;
        IsActor = argActor;
        IsTarget = argTarget;
        IsValue = argValue;
        IsSource = argSource;
        IsDamage = argDamage;
        IsTargetDefense = argTargetDefense;
        IsCounterPower = argCounterPower;
    }
}
