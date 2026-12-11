using UnityEngine;

/// <summary>
/// 플레이어 한 명과 적 한 명의 ATB 및 행동 기회 관리
/// </summary>
public sealed class BattleTurn
{
    // 유닛이 행동권을 얻는 ATB
    public const float MaxAtb = 100f;

    // 플레이어가 공격했을 때 합이 시작되는 적 ATB
    public const float ClashStart = 90f;

    // 플레이어가 한 번에 받는 기본 행동 횟수
    private const int ActionsPerTurn = 3;

    // 플레이어 행동 하나가 끝날 때 적에게 추가되는 ATB
    private const float AtbPerAction = 10f;

    /// <summary>
    /// 현재 플레이어 유닛
    /// </summary>
    public BattleUnit Player { get; }

    /// <summary>
    /// 현재 적 유닛
    /// </summary>
    public BattleUnit Enemy { get; }

    public float PlayerAtb { get; private set; }

    public float EnemyAtb { get; private set; } = 70f;

    /// <summary>
    /// 남은 행동횟수
    /// </summary>
    public int RemainingActions { get; private set; }

    /// <summary>
    /// 합 발생 여부
    /// </summary>
    public bool CanClash => EnemyAtb >= ClashStart && EnemyAtb < MaxAtb;

    /// <summary>
    /// /테스트
    /// </summary>
    public BattleTurn()
        : this(new BattleUnit(10, 0, 15f), new BattleUnit(10, 0, 10f))
    {
    }

    /// <summary>
    /// 지정된 두 유닛으로 전투를 시작합니다
    /// </summary>
    /// <param name="argPlayer">플레이어 전투</param>
    /// <param name="argEnemy">적 전투 유닛</param>
    public BattleTurn(BattleUnit argPlayer, BattleUnit argEnemy)
    {
        Player = argPlayer;
        Enemy = argEnemy;

        // 플레이어 턴 시작
        BeginPlayerTurn();
    }

    /// <summary>
    /// 한쪽 유닛이 먼저 준비되는 시점까지 ATB를 충전
    /// </summary>
    /// <param name="argDeltaTime">이번 프레임에 진행할 시간입니다.</param>
    public void Charge(float argDeltaTime)
    {
        float _playerSpeed = Player.ChargeSpeed;
        float _enemySpeed = Enemy.ChargeSpeed;

        float _untilPlayerReady = (MaxAtb - PlayerAtb) / _playerSpeed;
        float _untilEnemyReady = (MaxAtb - EnemyAtb) / _enemySpeed;
        float _step = Mathf.Min(argDeltaTime, Mathf.Min(_untilPlayerReady, _untilEnemyReady));

        PlayerAtb = _step >= _untilPlayerReady ? MaxAtb : PlayerAtb + _playerSpeed * _step;

        EnemyAtb = _step >= _untilEnemyReady ? MaxAtb : EnemyAtb + _enemySpeed * _step;
    }

    /// <summary>
    /// 플레이어 턴을 열고 기본 행동 횟수를 부여
    /// </summary>
    public void BeginPlayerTurn()
    {
        PlayerAtb = 0f;
        RemainingActions = ActionsPerTurn;
        Player.Buffs.BeginOwnerTurn();
    }

    /// <summary>
    /// 플레이어 행동 1회 처리후 적 atb 증가
    /// </summary>
    public void FinishPlayerAction()
    {
        RemainingActions--;
        EnemyAtb = Mathf.Min(MaxAtb, EnemyAtb + AtbPerAction);

        if (RemainingActions == 0) Player.Buffs.EndOwnerTurn();
    }

    /// <summary>
    /// 적의 atb 소비후 적 턴 시작
    /// </summary>
    public void BeginEnemyTurn()
    {
        EnemyAtb = 0f;
        Enemy.Buffs.BeginOwnerTurn();
    }

    /// <summary>
    /// 적 턴 종료
    /// </summary>
    public void EndEnemyTurn()
    {
        Enemy.Buffs.EndOwnerTurn();
    }
}