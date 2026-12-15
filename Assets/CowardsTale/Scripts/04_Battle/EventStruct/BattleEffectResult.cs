using System;
using System.Collections.Generic;

/// <summary>
/// 전투 효과 하나의 대상과 판정 시점의 수치 저장
/// </summary>
public readonly struct BattleEffectResult
{
    // 발생한 효과 종류
    public readonly BattleActionResult Result;

    // 효과를 사용한 유닛과 실제로 적용받은 유닛
    public readonly BattleUnit Actor;
    public readonly BattleUnit Target;

    // 버프면 증가량, 공격이면 최종 공격 위력
    public readonly int Value;

    // 공격 판정 시점의 대상 방어력
    public readonly int TargetDefense;

    // 합에 참여한 상대의 공격 위력
    public readonly int CounterPower;

    /// <summary>
    /// 방어와 남은 체력을 반영한 실제 피해량
    /// </summary>
    public readonly int IsDamage;

    // 이 결과를 발생시킨 스킬 효과. 기본 행동은 null
    public readonly SkillEffect Source;

    /// <summary>
    /// 효과가 발생한 떄의 결과를 저장
    /// </summary>
    /// <param name="argResult">효과 결과 종류</param>
    /// <param name="argActor">효과를 사용한 유닛</param>
    /// <param name="argTarget">실제 적용 대상</param>
    /// <param name="argValue">공격 위력 또는 버프 증가량</param>
    /// <param name="argSource">원본 스킬 효과</param>
    /// <param name="argTargetDefense">공격 당시 대상 방어력</param>
    /// <param name="argCounterPower">합 당시 상대 공격 위력</param>
    /// <param name="argDamage">실제 피해량</param>
    public BattleEffectResult(BattleActionResult argResult, BattleUnit argActor,
        BattleUnit argTarget, int argValue = 0, SkillEffect argSource = null,
        int argTargetDefense = 0, int argCounterPower = 0, int argDamage = 0)
    {
        Result = argResult;
        Actor = argActor;
        Target = argTarget;
        Value = argValue;
        Source = argSource;
        IsDamage = argDamage;
        TargetDefense = argTargetDefense;
        CounterPower = argCounterPower;
    }
}
