using UnityEngine;

public class DialogueInteract : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.Dialogue;

    [field: SerializeField]
    public Transform PromptAnchor { get; private set;}

    [field: SerializeField]
    public string ActionText { get; private set; }

    [field: SerializeField]
    public DialogueData InteractDialogueData {get; private set;}= null;
    public void Interact()
    {
        UIManager.Instance.Show("Dialogue");
    }
}
