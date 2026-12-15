/// <summary>
/// 전투 행동 결과
/// </summary>
public enum BattleActionResult
{
    /// <summary>
    /// 일방공격
    /// </summary>
    OneSidedAttack,

    /// <summary>
    /// 합
    /// </summary>
    Clash,

    /// <summary>
    /// 방어 시작
    /// </summary>
    Guard,

    /// <summary>
    /// 적 공격
    /// </summary>
    EnemyAttack,

    /// <summary>
    /// 적 공격 방어
    /// </summary>
    GuardedEnemyAttack,

    /// <summary>
    /// 버프 적용
    /// </summary>
    BuffApplied,

    /// <summary>
    /// 스킬 사용
    /// </summary>
    SkillUsed
}