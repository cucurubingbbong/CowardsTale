using System;

/// <summary>
/// 전투에 참가한 유닛 한 명의 기본 능력치와 전투 상태
/// </summary>
public sealed class BattleUnit
{
    // 버프 적용 전 기본 공격 위력
    private readonly int m_baseAttack;

    // 버프 적용 전 기본 방어력
    private readonly int m_baseDefense;

    // 버프 적용 전 초당 ATB 충전량
    private readonly float m_baseChargeSpeed;

    /// <summary>
    /// 버프 컨트롤러
    /// </summary>
    public BuffController Buffs { get; } = new BuffController();

    // 방어 중인지
    public bool IsGuarding { get; private set; }

    /// <summary>
    /// 기본 공격력
    /// </summary>
    public int BaseAttack => m_baseAttack;

    // 버프 반영 방어력
    public int Defense => m_baseDefense + Buffs.GetBonus(BuffStatType.Defense);

    // 속도 반영 충전속도
    public float ChargeSpeed => m_baseChargeSpeed + Buffs.GetBonus(BuffStatType.Speed);

    /// <summary>
    /// 전투 상태를 가진 유닛 생성
    /// </summary>
    /// <param name="argBaseAttack">기본 공격 위력입니다</param>
    /// <param name="argBaseDefense">기본 방어력입니다</param>
    /// <param name="argBaseChargeSpeed">초당 기본 ATB 충전량입니다</param>
    public BattleUnit(int argBaseAttack, int argBaseDefense, float argBaseChargeSpeed)
    {
        m_baseAttack = argBaseAttack;
        m_baseDefense = argBaseDefense;
        m_baseChargeSpeed = Math.Max(0.01f, argBaseChargeSpeed);
    }

    /// <summary>
    /// 지정한 위력에 현재 유닛의 공격력 버프를 더함
    /// </summary>
    /// <param name="argPower">기본 공격 또는 스킬에 설정된 위력입니다</param>
    /// <returns>이번 공격에 사용할 최종 공격 위력입니다</returns>
    public int GetAttackPower(int argPower)
    {
        return argPower + Buffs.GetBonus(BuffStatType.Attack);
    }

    /// <summary>
    /// 방어상태 키기
    /// </summary>
    public void BeginGuard() => IsGuarding = true;

    /// <summary>
    /// 방어상태 해제하기
    /// </summary>
    public void EndGuard() => IsGuarding = false;
    
}