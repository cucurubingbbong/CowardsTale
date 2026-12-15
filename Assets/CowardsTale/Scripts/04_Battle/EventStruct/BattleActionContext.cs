/// <summary>
/// 전투 행동에 필요한 시전자와 대상
/// </summary>
public readonly struct BattleActionContext
{
    /// <summary>
    /// 진행 중인 전투
    /// </summary>
    private readonly BattleTurn m_turn;

    /// <summary>
    /// 시전자
    /// </summary>
    public BattleUnit IsActor { get; }

    /// <summary>
    /// 행동 대상
    /// </summary>
    public BattleUnit IsTarget { get; }

    /// <summary>
    /// 행동 순서에 따른 시전자와 대상 설정
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    /// <param name="argIsPlayerAction">플레이어의 행동이면 true</param>
    public BattleActionContext(BattleTurn argTurn, bool argIsPlayerAction)
    {
        m_turn = argTurn;
        IsActor = argIsPlayerAction ? argTurn.IsPlayerUnit : argTurn.IsEnemyUnit;
        IsTarget = argIsPlayerAction ? argTurn.IsEnemyUnit : argTurn.IsPlayerUnit;
    }

    /// <summary>
    /// 양쪽 유닛의 현재 상태로 공격 판정
    /// </summary>
    /// <param name="argPower">버프 적용 전 위력</param>
    /// <param name="argSource">공격을 발생시킨 스킬 효과</param>
    /// <returns>공격 방식과 실제 판정에 사용한 수치</returns>
    public BattleEffectResult ResolveAttack(int argPower, SkillEffect argSource = null)
    {
        // 합 여부는 행동권 소비 전의 대상 슬롯 기준
        bool _isPlayer = IsActor == m_turn.IsPlayerUnit;
        bool _isClash = _isPlayer && m_turn.IsClash;

        // 합에 참여한 적의 턴 시작
        if (_isClash) m_turn.BeginEnemyTurn();

        // 버프 적용 시점의 위력과 방어력
        int _power = IsActor.IsAttackPower(argPower);
        int _defense = IsTarget.IsDefense;
        int _counterPower = 0;
        BattleActionResult _result;
        // 실제 체력 감소량
        int _damage = 0;

        if (_isClash)
        {
            _result = BattleActionResult.Clash;
            _counterPower = m_turn.IsTarget.IsPower;

            // 합 승자만 공격 , 무승부는 피해 없음
            if (_power > _counterPower) _damage = IsTarget.ApplyDamage(_power);
            else if (_power < _counterPower) _damage = IsActor.ApplyDamage(_counterPower);

            IsTarget.IsBuffs.FinishOwnerAttack();

            // 적이 합에서 이긴 경우에만 공격 뒤의 버프 적용
            SkillData _skill = m_turn.IsTarget.IsSkill;
            if (_power < _counterPower && _skill != null)
                _skill.ApplyAfterAttack(new BattleActionContext(m_turn, false));
            m_turn.EndEnemyTurn();
        }
        else if (_isPlayer)
        {
            _result = BattleActionResult.OneSidedAttack;
            _damage = IsTarget.ApplyDamage(_power);
        }
        else
        {
            _result = IsTarget.IsGuarding ? BattleActionResult.GuardedEnemyAttack : BattleActionResult.EnemyAttack;

            if (!IsTarget.IsGuarding) _damage = IsTarget.ApplyDamage(_power);
            IsTarget.EndGuard();
        }

        IsActor.IsBuffs.FinishOwnerAttack();

        return new BattleEffectResult(_result, IsActor, IsTarget, _power, argSource, _defense, _counterPower, _damage);
    }
}
