using UnityEngine;

public class NpcInteract : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.Talk;
    public void Interact()
    {
        
    }
}
