

/// <summary>
/// 버프가 변경하는 능력치
/// </summary>
public enum BuffStatType
{
    Attack,
    Defense,
    Speed
}

/// <summary>
/// 버프를 해제할 시점
/// </summary>
public enum BuffDurationType
{
    UntilNextAttack,
    OwnerTurns,
    UntilBattleEnd
}

/// <summary>
/// 스킬 효과를 적용할 유닛
/// </summary>
public enum SkillTargetType
{
    Self,
    Target
}
