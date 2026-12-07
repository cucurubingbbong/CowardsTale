using UnityEngine;

public sealed class BattleTurn
{
    public const float MaxAtb = 100f;
    public const float ClashStart = 90f;

    private const int ActionsPerTurn = 3;
    private const float AtbPerAction = 10f;
    private const float EnemyChargeSpeed = 10f;
    private const float PlayerChargeSpeed = EnemyChargeSpeed * 1.5f;

    public float PlayerAtb { get; private set; }
    public float EnemyAtb { get; private set; } = 70f;
    public int RemainingActions { get; private set; } = ActionsPerTurn;
    public bool IsGuarding { get; private set; }

    public bool CanClash => EnemyAtb >= ClashStart && EnemyAtb < MaxAtb;

    public void Charge(float deltaTime)
    {
        float untilPlayerReady = (MaxAtb - PlayerAtb) / PlayerChargeSpeed;
        float untilEnemyReady = (MaxAtb - EnemyAtb) / EnemyChargeSpeed;
        float step = Mathf.Min(deltaTime, Mathf.Min(untilPlayerReady, untilEnemyReady));

        PlayerAtb = step >= untilPlayerReady ? MaxAtb : PlayerAtb + PlayerChargeSpeed * step;

        EnemyAtb = step >= untilEnemyReady ? MaxAtb : EnemyAtb + EnemyChargeSpeed * step;
    }

    public void BeginPlayerTurn()
    {
        PlayerAtb = 0f;
        RemainingActions = ActionsPerTurn;
    }

    public void FinishPlayerAction()
    {
        RemainingActions--;
        EnemyAtb = Mathf.Min(MaxAtb, EnemyAtb + AtbPerAction);
    }

    public void SpendEnemyAtb() => EnemyAtb = 0f;
    public void BeginGuard() => IsGuarding = true;
    public void EndGuard() => IsGuarding = false;
}