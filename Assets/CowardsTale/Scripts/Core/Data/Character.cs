using UnityEngine;

/// <summary>
/// 캐릭터 데이터 클래스
/// </summary>
[System.Serializable]
public class Character
{
    [SerializeField] private string characterName;
    public string CharacterName => characterName;
    [SerializeField] private UnitStat baseStat; 
    public UnitStat BaseStat => baseStat;         

    public int CurrentHp { get; private set; }

    public Character(string argUnitName , UnitStat argbaseStat)
    {
        characterName = argUnitName;
        this.baseStat = argbaseStat;
        Initialize();
    }
    public void Initialize()
    {
        CurrentHp = BaseStat.MaxHp;
    }
}