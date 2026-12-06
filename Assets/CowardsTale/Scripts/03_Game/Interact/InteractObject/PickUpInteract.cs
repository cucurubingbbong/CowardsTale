using UnityEngine;

public class PickUpInteract : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.PickUp;

    [field: SerializeField]
    public Transform PromptAnchor { get; private set; }

    [field: SerializeField]
    public string ActionText { get; private set; } = "줍기";

    [SerializeField] private string itemId;
    [SerializeField, Min(1)] private int amount = 1;

    private bool collected;

    public void Interact()
    {
        if (collected)
            return;

        DataManager dataManager = DataManager.Instance;
        if (dataManager == null || !dataManager.Inventory.TryAddItem(itemId, amount)) return;

        collected = true;
        Destroy(gameObject);
    }
}