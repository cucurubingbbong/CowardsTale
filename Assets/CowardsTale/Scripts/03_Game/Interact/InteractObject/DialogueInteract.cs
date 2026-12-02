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
    public DialogueNode InteractDialogueNode {get; private set;}
    public void Interact()
    {
        UIManager.Instance.Show("Dialogue");
        InputManager.Instance.CurrentState = InputState.UI;
        EventBus.Publish<DialogueNode>(InteractDialogueNode);
    }
}
