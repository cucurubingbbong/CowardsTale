using System;
using System.Collections.Generic;

/// <summary>
/// 전투 행동 한 번의 정산이 끝났을 때 발생
/// </summary>
public readonly struct BattleActionResolvedEvent
{
    // 행동 전체의 결과
    public readonly BattleActionResult Result;

    // 실제 실행 순서대로 저장한 개별 효과
    public readonly IReadOnlyList<BattleEffectResult> Effects;

    /// <summary>
    /// 기본 공격이나 방어처럼 단일 효과의 이벤트를 생성
    /// </summary>
    /// <param name="argEffect">실행한 효과</param>
    public BattleActionResolvedEvent(BattleEffectResult argEffect)
        : this(argEffect.Result, new[] { argEffect })
    {
    }

    /// <summary>
    /// 여러 효과를 가진 행동의 이벤트를 생성
    /// </summary>
    /// <param name="argResult">행동 전체의 결과</param>
    /// <param name="argEffects">실행 순서로 기록한 효과</param>
    public BattleActionResolvedEvent(
        BattleActionResult argResult, BattleEffectResult[] argEffects)
    {
        Result = argResult;
        Effects = Array.AsReadOnly(argEffects);
    }
}