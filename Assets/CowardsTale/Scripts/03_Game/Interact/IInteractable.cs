using UnityEngine;

public interface IInteractable
{
    InteractType InteractType { get; }

    Transform PromptAnchor { get; }
    string ActionText { get; }
    void Interact();
}