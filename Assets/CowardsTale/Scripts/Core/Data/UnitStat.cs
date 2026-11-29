using Unity.VisualScripting;

/// <summary>
/// 유닛 스탯 구조체
/// </summary>
public struct UnitStat
{
    public int MaxHp;

    public int Atk;

    public int Def;

    public int Speed;

    public int Luck;

    public UnitStat(int argMaxHp, int argAtk, int argDef, int argSpeed, int argLuck)
    {
        MaxHp = argMaxHp;
        Atk = argAtk;
        Def = argDef;
        Speed = argSpeed;
        Luck = argLuck;
    }
}