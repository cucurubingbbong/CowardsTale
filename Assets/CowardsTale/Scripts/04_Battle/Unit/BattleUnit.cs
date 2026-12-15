using System;
using UnityEngine;

/// <summary>
/// 전투 유닛의 능력치와 현재 상태
/// </summary>
public sealed class BattleUnit
{
    /// <summary>
    /// 기본 공격력
    /// </summary>
    private readonly int m_baseAttack;

    /// <summary>
    /// 기본 방어력
    /// </summary>
    private readonly int m_baseDefense;

    /// <summary>
    /// 초당 기본 ATB 충전량
    /// </summary>
    private readonly float m_baseChargeSpeed;

    /// <summary>
    /// 버프 컨트롤러
    /// </summary>
    public BuffController IsBuffs { get; } = new BuffController();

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

    /// <summary>
    /// 방어 중인지
    /// </summary>
    public bool IsGuarding { get; private set; }

    /// <summary>
    /// 기본 공격력
    /// </summary>
    public int IsBaseAttack => m_baseAttack;

    /// <summary>
    /// 버프 적용 후 방어력
    /// </summary>
    public int IsDefense => m_baseDefense + IsBuffs.IsBonus(BuffStatType.Defense);

    /// <summary>
    /// 버프 적용 후 초당 ATB 충전량
    /// </summary>
    public float IsChargeSpeed => m_baseChargeSpeed + IsBuffs.IsBonus(BuffStatType.Speed);

    /// <summary>
    /// 전투 유닛 초기화
    /// </summary>
    /// <param name="argBaseAttack">기본 공격력</param>
    /// <param name="argBaseDefense">기본 방어력</param>
    /// <param name="argBaseChargeSpeed">초당 기본 ATB 충전량</param>
    /// <param name="argMaxHp">시작 체력 , 최소 1</param>
    /// <param name="argMana">시작 마나</param>
    /// <param name="argCell">시작 칸 , 월드 X와 Z 기준</param>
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
    /// 행동 예측용 유닛 복사
    /// </summary>
    /// <param name="argUnit">현재 전투에 참여 중인 유닛</param>
    internal BattleUnit(BattleUnit argUnit)
        : this(argUnit.m_baseAttack, argUnit.m_baseDefense, argUnit.m_baseChargeSpeed,
            argUnit.IsMaxHp, argUnit.IsMaxMana, argUnit.IsCell)
    {
        IsHp = argUnit.IsHp;
        IsMana = argUnit.IsMana;
        IsGuarding = argUnit.IsGuarding;
        IsBuffs.CopyFrom(argUnit.IsBuffs);
    }

    /// <summary>
    /// 버프 적용 후 공격 위력 계산
    /// </summary>
    /// <param name="argPower">버프 적용 전 위력</param>
    /// <returns>버프가 적용된 공격 위력</returns>
    public int IsAttackPower(int argPower)
    {
        return argPower + IsBuffs.IsBonus(BuffStatType.Attack);
    }

    /// <summary>
    /// 방어력 차감 후 남은 체력까지 피해 적용
    /// </summary>
    /// <param name="argPower">공격 위력</param>
    /// <returns>실제로 줄어든 체력</returns>
    public int ApplyDamage(int argPower)
    {
        // 초과 피해 제외
        int _damage = Math.Min(IsHp, Math.Max(0, argPower - IsDefense));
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
    /// 방어 시작
    /// </summary>
    public void BeginGuard() => IsGuarding = true;

    /// <summary>
    /// 방어 해제
    /// </summary>
    public void EndGuard() => IsGuarding = false;
}
