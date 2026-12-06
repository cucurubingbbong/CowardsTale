using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    [SerializeField] private Character playerCharacter;

    public Character PlayerCharacter => playerCharacter;

    public Inventory Inventory { get; } = new Inventory();
    
    public void SetPlayerCharacter(Character character)
    {
        playerCharacter = character;
    }
}
