using UnityEngine;

public class NpcInteract : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.Talk;

    [field: SerializeField]
    public Transform PromptAnchor { get; private set;}

    [field: SerializeField]
    public string ActionText { get; private set; }
    public void Interact()
    {
        UIManager.Instance.Show("Dialogue");
    }
}
