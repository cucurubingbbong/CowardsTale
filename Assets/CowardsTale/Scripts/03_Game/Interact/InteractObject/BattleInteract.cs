using UnityEngine;

public class BattleInteract : MonoBehaviour, IInteractable
{
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.Battle;

    [field: SerializeField]
    public Transform PromptAnchor { get; private set; }

    [field: SerializeField]
    public string ActionText { get; private set; }

    [field: SerializeField]
    public DialogueNode InteractDialogueNode { get; private set; }
    public void Interact()
    {
        GameSceneManager.Instance.LoadScene(SceneName.Battle);
        UIManager.Instance.Show("Battle");
        InputManager.Instance.CurrentState = InputState.UI;
        // 이벤트 버스 전투 시작 발행? 아마도
    }
}
