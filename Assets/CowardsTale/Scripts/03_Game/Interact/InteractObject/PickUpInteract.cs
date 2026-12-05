using UnityEngine;

public class PickUpInteract : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.Dialogue;

    [field: SerializeField]
    public Transform PromptAnchor { get; private set; }

    [field: SerializeField]
    public string ActionText { get; private set; }

    public void Interact()
    {
        // DataManager의 플레이어 인벤토리 매니저에 상호작용하게 하기
        // 필드 오브젝트 삭제?
    }
}
