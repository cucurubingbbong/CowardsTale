using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 필드의 전투 상대
/// </summary>
public class BattleInteract : MonoBehaviour, IInteractable
{
    /// <summary>
    /// 상호작용 종류
    /// </summary>
    [field: SerializeField]
    public InteractType InteractType { get; private set; } = InteractType.Battle;

    /// <summary>
    /// 상호작용 안내 위치
    /// </summary>
    [field: SerializeField]
    public Transform PromptAnchor { get; private set; }

    /// <summary>
    /// 상호작용 안내 문구
    /// </summary>
    [field: SerializeField]
    public string ActionText { get; private set; }

    /// <summary>
    /// 상호작용 대화 노드
    /// </summary>
    [field: SerializeField, FormerlySerializedAs("<InteractDialogueNode>k__BackingField")]
    public DialogueNode IsInteractDialogueNode { get; private set; }

    /// <summary>
    /// 상호작용으로 전투 씬 진입
    /// </summary>
    public void Interact()
    {
        if (GameSceneManager.Instance == null || GameSceneManager.Instance.IsLoading) return;
        GameSceneManager.Instance.LoadScene(SceneName.Battle);
    }
}
