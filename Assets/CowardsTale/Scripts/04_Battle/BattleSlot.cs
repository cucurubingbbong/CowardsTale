using UnityEngine;

/// <summary>
/// 적 한 마리의 독립된 공격 기회
/// </summary>
public sealed class BattleSlot
{
    /// <summary>
    /// 체력과 버프를 공유할 적
    /// </summary>
    public BattleUnit IsOwner { get; }

    /// <summary>
    /// 전장 배치 순서 , 0부터 시작
    /// </summary>
    public int IsEnemyIndex { get; }

    /// <summary>
    /// 슬롯별 충전 속도 배율
    /// </summary>
    private readonly float m_speedRate;

    /// <summary>
    /// 현재 충전량
    /// </summary>
    public float IsAtb { get; private set; }

    /// <summary>
    /// 버프를 반영한 초당 충전량
    /// </summary>
    public float IsSpeed => Mathf.Max(.01f, IsOwner.IsChargeSpeed * m_speedRate);

    /// <summary>
    /// 적 행동까지 남은 시간(초)
    /// </summary>
    public float IsTimeLeft => (BattleTurn.m_maxAtb - IsAtb) / IsSpeed;

    /// <summary>
    /// 적 공격 슬롯 초기화
    /// </summary>
    /// <param name="argOwner">슬롯 소유자</param>
    /// <param name="argEnemyIndex">전장 배치 순서</param>
    /// <param name="argAtb">전투 시작 충전량</param>
    /// <param name="argSpeedRate">충전 속도 배율</param>
    public BattleSlot(BattleUnit argOwner, int argEnemyIndex, float argAtb, float argSpeedRate = 1f)
    {
        IsOwner = argOwner;
        IsEnemyIndex = argEnemyIndex;
        m_speedRate = argSpeedRate;
        IsAtb = Mathf.Clamp(argAtb, 0f, BattleTurn.m_maxAtb);
    }

    /// <summary>
    /// 시간 경과 또는 플레이어 행동에 따른 충전
    /// </summary>
    /// <param name="argAmount">추가 충전량</param>
    internal void Charge(float argAmount)
    {
        IsAtb = Mathf.Min(BattleTurn.m_maxAtb, IsAtb + argAmount);
    }

    /// <summary>
    /// 공격 또는 합으로 해당 슬롯의 행동권 소비
    /// </summary>
    internal void Consume() => IsAtb = 0f;
}
