/// <summary>
/// 버프가 변경하는 능력치
/// </summary>
public enum BuffStatType
{
    /// <summary>
    /// 공격력
    /// </summary>
    Attack,

    /// <summary>
    /// 방어력
    /// </summary>
    Defense,

    /// <summary>
    /// ATB 충전 속도
    /// </summary>
    Speed
}

/// <summary>
/// 버프를 해제할 시점
/// </summary>
public enum BuffDurationType
{
    /// <summary>
    /// 다음 공격 판정까지
    /// </summary>
    UntilNextAttack,

    /// <summary>
    /// 유닛 턴 수 기준
    /// </summary>
    OwnerTurns,

    /// <summary>
    /// 전투 종료까지
    /// </summary>
    UntilBattleEnd
}

/// <summary>
/// 스킬 효과를 적용할 유닛
/// </summary>
public enum SkillTargetType
{
    /// <summary>
    /// 시전자
    /// </summary>
    Self,

    /// <summary>
    /// 상대 유닛
    /// </summary>
    Target
}
