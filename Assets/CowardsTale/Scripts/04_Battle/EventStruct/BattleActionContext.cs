/// <summary>
/// 이번 행동의 시전자와 상대를 묶어 효과에 전달
/// </summary>
public readonly struct BattleActionContext
{
    // 이번 행동이 진행되는 전투
    private readonly BattleTurn m_turn;

    // 시전자
    public BattleUnit Actor { get; }

    // 타겟
    public BattleUnit Target { get; }

    /// <summary>
    /// 현재 행동 주체에 맞춰 시전자와 상대를 설정
    /// </summary>
    /// <param name="argTurn">현재 전투.</param>
    /// <param name="argIsPlayerAction">플레이어의 행동이면 true</param>
    public BattleActionContext(BattleTurn argTurn, bool argIsPlayerAction)
    {
        m_turn = argTurn;
        Actor = argIsPlayerAction ? argTurn.Player : argTurn.Enemy;
        Target = argIsPlayerAction ? argTurn.Enemy : argTurn.Player;
    }

    /// <summary>
    /// 양쪽 유닛의 현재 상태로 공격 판정
    /// </summary>
    /// <param name="argPower">버프 적용 전 위력</param>
    /// <param name="argSource">공격을 발생시킨 스킬 효과</param>
    /// <returns>공격 방식과 실제 판정에 사용한 수치</returns>
    public BattleEffectResult ResolveAttack(int argPower, SkillEffect argSource = null)
    {
        bool _isPlayer = Actor == m_turn.Player;
        bool _isClash = _isPlayer && m_turn.CanClash;

        // 버프 정리
        if (_isClash) m_turn.BeginEnemyTurn();

        int _power = Actor.GetAttackPower(argPower);
        int _defense = Target.Defense;
        int _counterPower = 0;
        BattleActionResult _result;

        if (_isClash)
        {
            _result = BattleActionResult.Clash;
            _counterPower = Target.GetAttackPower(Target.BaseAttack);

            Target.Buffs.FinishOwnerAttack();
            m_turn.EndEnemyTurn();
        }
        else if (_isPlayer)
        {
            _result = BattleActionResult.OneSidedAttack;
        }
        else
        {
            _result = Target.IsGuarding ? BattleActionResult.GuardedEnemyAttack : BattleActionResult.EnemyAttack;

            Target.EndGuard();
        }

        Actor.Buffs.FinishOwnerAttack();

        return new BattleEffectResult(_result, Actor, Target, _power, argSource, _defense, _counterPower);
    }
}