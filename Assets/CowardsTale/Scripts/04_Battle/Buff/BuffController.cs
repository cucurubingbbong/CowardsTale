using System.Collections.Generic;
using System;

/// <summary>
/// 소유 유닛 한 명에게 적용된 버프의 수치와 지속시간 관리
/// </summary>
public sealed class BuffController
{
    // 현재 유닛에게 적용된 버프 목록
    private readonly List<ActiveBuff> m_buffs = new();

    // 소유 유닛이 지금까지 시작한 턴 수
    private int m_ownerTurn;

    // 현재 소유 유닛의 행동 기회가 열려 있는지 여부
    private bool m_isOwnerTurn;

    /// <summary>
    /// 전투중 활성화하 ㄹ버프
    /// </summary>
    private readonly struct ActiveBuff
    {
        // 변경할 능력치
        public readonly BuffStatType Stat;

        // 해당 능력치에 더할 수치
        public readonly int Bonus;

        // 버프를 제거할 기준
        public readonly BuffDurationType Duration;

        // 턴 기반 버프를 제거할 소유 유닛의 턴 번호
        public readonly int ExpireOnTurn;

        /// <summary>
        /// 버프의 적용 수치와 만료 조건을 저장
        /// </summary>
        /// <param name="argStat">변경할 능력치</param>
        /// <param name="argBonus">능력치 증가량</param>
        /// <param name="argDuration">버프의 만료 기준</param>
        /// <param name="argExpireOnTurn">버프를 제거할 턴 번호</param>
        public ActiveBuff(BuffStatType argStat, int argBonus,
            BuffDurationType argDuration, int argExpireOnTurn)
        {
            Stat = argStat;
            Bonus = argBonus;
            Duration = argDuration;
            ExpireOnTurn = argExpireOnTurn;
        }
    }

    /// <summary>
    /// 소유 유닛에게 버프 추가
    /// </summary>
    /// <param name="argStat">증가시킬 능력치</param>
    /// <param name="argBonus">양수 증가량</param>
    /// <param name="argDuration">버프의 만료 기준</param>
    /// <param name="argTurnCount">버프의 지속턴</param>
    /// <returns>실제로 적용한 증가량</returns>
    public int AddBuff(BuffStatType argStat, int argBonus,
        BuffDurationType argDuration, int argTurnCount)
    {
        if (argBonus <= 0) return 0;

        int _expireOnTurn = 0;

        if (argDuration == BuffDurationType.OwnerTurns)
        {
            // 턴 밖에서 받았다면 다가오는 소유자 턴을 첫 턴으로 계산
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
    public int GetBonus(BuffStatType argStat)
    {
        int _total = 0;

        foreach (ActiveBuff _buff in m_buffs)
        {
            if (_buff.Stat == argStat) _total += _buff.Bonus;
        }

        return _total;
    }

    /// <summary>
    /// 소유 유닛의 새 턴을 시작하고 만료된 버프를 제거
    /// </summary>
    public void BeginOwnerTurn()
    {
        m_ownerTurn++;
        m_isOwnerTurn = true;

        for (int _index = m_buffs.Count - 1; _index >= 0; _index--)
        {
            ActiveBuff _buff = m_buffs[_index];

            if (_buff.Duration == BuffDurationType.OwnerTurns && _buff.ExpireOnTurn <= m_ownerTurn)
            {
                m_buffs.RemoveAt(_index);
            }
        }
    }

    /// <summary>
    /// 소유 유닛의 현재 행동 기회 종료
    /// </summary>
    public void EndOwnerTurn()
    {
        m_isOwnerTurn = false;
    }

    /// <summary>
    /// 소유 유닛의 공격이 판정된 뒤 다음 공격까지인 버프 제거
    /// </summary>
    public void FinishOwnerAttack()
    {
        m_buffs.RemoveAll(_buff => _buff.Duration == BuffDurationType.UntilNextAttack);
    }
}