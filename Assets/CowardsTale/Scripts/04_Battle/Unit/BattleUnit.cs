using System;
using UnityEngine;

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

    /// <summary>
    /// 최대 체력
    /// </summary>
    public int IsMaxHp { get; }

    /// <summary>
    /// 현재 체력
    /// </summary>
    public int IsHp { get; private set; }

    /// <summary>
    /// 행동 가능한 생존 유닛인지
    /// </summary>
    public bool IsAlive => IsHp > 0;

    /// <summary>
    /// 전장 바닥의 칸 좌표
    /// </summary>
    public Vector2Int IsCell { get; private set; }

    /// <summary>
    /// 최대 마나
    /// </summary>
    public int IsMaxMana { get; }

    /// <summary>
    /// 현재 마나
    /// </summary>
    public int IsMana { get; private set; }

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
    /// <param name="argMaxHp">시작 체력, 최소 1</param>
    /// <param name="argMana">시작 마나</param>
    /// <param name="argCell">시작 칸, 월드 X와 Z 기준</param>
    public BattleUnit(int argBaseAttack, int argBaseDefense, float argBaseChargeSpeed, int argMaxHp = 100,
        int argMana = 0, Vector2Int argCell = default)
    {
        IsCell = argCell;
        IsMana = IsMaxMana = Math.Max(0, argMana);
        IsHp = IsMaxHp = Math.Max(1, argMaxHp);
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
    /// 방어력 차감 후 남은 체력까지 피해 적용
    /// </summary>
    /// <param name="argPower">공격 위력</param>
    /// <returns>실제로 줄어든 체력</returns>
    public int ApplyDamage(int argPower)
    {
        // 초과 피해 제외
        int _damage = Math.Min(IsHp, Math.Max(0, argPower - Defense));
        IsHp -= _damage;
        return _damage;
    }

    /// <summary>
    /// 전투 중 위치 변경
    /// </summary>
    /// <param name="argCell">이동할 칸</param>
    internal void Move(Vector2Int argCell) => IsCell = argCell;

    /// <summary>
    /// 예약한 스킬 실행 시 마나 차감
    /// </summary>
    /// <param name="argCost">사용량</param>
    internal void SpendMana(int argCost) => IsMana = Math.Max(0, IsMana - argCost);

    /// <summary>
    /// 방어상태 키기
    /// </summary>
    public void BeginGuard() => IsGuarding = true;

    /// <summary>
    /// 방어상태 해제하기
    /// </summary>
    public void EndGuard() => IsGuarding = false;

}
