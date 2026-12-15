using UnityEngine;

/// <summary>
/// 필드의 전투 상대
/// </summary>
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

    /// <summary>
    /// 상호작용으로 전투 씬 진입
    /// </summary>
    public void Interact()
    {
        if (GameSceneManager.Instance == null || GameSceneManager.Instance.IsLoading) return;
        GameSceneManager.Instance.LoadScene(SceneName.Battle);
    }
}
