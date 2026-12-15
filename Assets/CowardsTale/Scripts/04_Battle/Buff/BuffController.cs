using System.Collections.Generic;
using System;

/// <summary>
/// 유닛별 버프와 지속 시간 관리
/// </summary>
public sealed class BuffController
{
    /// <summary>
    /// 적용 중인 버프 목록
    /// </summary>
    private readonly List<ActiveBuff> m_buffs = new();

    /// <summary>
    /// 유닛의 턴 횟수
    /// </summary>
    private int m_ownerTurn;

    /// <summary>
    /// 해당 유닛의 턴인지
    /// </summary>
    private bool m_isOwnerTurn;

    /// <summary>
    /// 적용 중인 버프
    /// </summary>
    private readonly struct ActiveBuff
    {
        /// <summary>
        /// 적용할 능력치
        /// </summary>
        public BuffStatType IsStat { get; }

        /// <summary>
        /// 능력치 증가량
        /// </summary>
        public int IsBonus { get; }

        /// <summary>
        /// 버프 해제 조건
        /// </summary>
        public BuffDurationType IsDuration { get; }

        /// <summary>
        /// 버프를 해제할 턴 번호
        /// </summary>
        public int IsExpireOnTurn { get; }

        /// <summary>
        /// 증가량과 해제 조건 초기화
        /// </summary>
        /// <param name="argStat">변경할 능력치</param>
        /// <param name="argBonus">능력치 증가량</param>
        /// <param name="argDuration">버프의 만료 기준</param>
        /// <param name="argExpireOnTurn">버프를 제거할 턴 번호</param>
        public ActiveBuff(BuffStatType argStat, int argBonus,
            BuffDurationType argDuration, int argExpireOnTurn)
        {
            IsStat = argStat;
            IsBonus = argBonus;
            IsDuration = argDuration;
            IsExpireOnTurn = argExpireOnTurn;
        }
    }

    /// <summary>
    /// 행동 예측용 버프와 만료 시점 복사
    /// </summary>
    /// <param name="argSource">현재 유닛의 버프</param>
    internal void CopyFrom(BuffController argSource)
    {
        m_ownerTurn = argSource.m_ownerTurn;
        m_isOwnerTurn = argSource.m_isOwnerTurn;
        m_buffs.Clear();
        m_buffs.AddRange(argSource.m_buffs);
    }

    /// <summary>
    /// 소유 유닛에게 버프 추가
    /// </summary>
    /// <param name="argStat">증가시킬 능력치</param>
    /// <param name="argBonus">증가량 , 0 이하는 무시</param>
    /// <param name="argDuration">버프의 만료 기준</param>
    /// <param name="argTurnCount">지속 턴 수 , 최소 1턴</param>
    /// <returns>실제로 적용한 증가량</returns>
    public int AddBuff(BuffStatType argStat, int argBonus,
        BuffDurationType argDuration, int argTurnCount)
    {
        if (argBonus <= 0) return 0;

        // 턴 수로 해제하지 않는 버프는 0
        int _expireOnTurn = 0;

        if (argDuration == BuffDurationType.OwnerTurns)
        {
            // 상대 턴에 받으면 내 다음 턴부터 계산
            int _firstTurn = m_isOwnerTurn ? m_ownerTurn : m_ownerTurn + 1;
            _expireOnTurn = _firstTurn + Math.Max(1, argTurnCount);
        }

        m_buffs.Add(new ActiveBuff(argStat, argBonus, argDuration, _expireOnTurn));
        return argBonus;
    }

    /// <summary>
    /// 지정한 능력치에 적용된 버프를 합산
    /// </summary>
    /// <param name="argStat">조회할 능력치</param>
    /// <returns>현재 활성화된 버프 증가량의 합</returns>
    public int IsBonus(BuffStatType argStat)
    {
        // 같은 능력치의 증가량 합계
        int _total = 0;

        foreach (ActiveBuff _buff in m_buffs)
        {
            if (_buff.IsStat == argStat) _total += _buff.IsBonus;
        }

        return _total;
    }

    /// <summary>
    /// 턴 시작 시 만료된 버프 제거
    /// </summary>
    public void BeginOwnerTurn()
    {
        m_ownerTurn++;
        m_isOwnerTurn = true;

        for (int _index = m_buffs.Count - 1; _index >= 0; _index--)
        {
            // 만료된 버프부터 역순으로 제거
            ActiveBuff _buff = m_buffs[_index];

            if (_buff.IsDuration == BuffDurationType.OwnerTurns && _buff.IsExpireOnTurn <= m_ownerTurn)
            {
                m_buffs.RemoveAt(_index);
            }
        }
    }

    /// <summary>
    /// 유닛 턴 종료
    /// </summary>
    public void EndOwnerTurn()
    {
        m_isOwnerTurn = false;
    }

    /// <summary>
    /// 공격 판정 후 1회성 버프 제거
    /// </summary>
    public void FinishOwnerAttack()
    {
        m_buffs.RemoveAll(argBuff => argBuff.IsDuration == BuffDurationType.UntilNextAttack);
    }
}
