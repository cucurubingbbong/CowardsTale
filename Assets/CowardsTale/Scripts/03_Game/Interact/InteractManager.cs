using UnityEngine;

public class InteractManager : MonoBehaviour
{
    [Header("상호작용 설정")]
    [SerializeField] private float m_interactDistance = 3f;
    [SerializeField] private LayerMask m_interactLayer = 5;
    [SerializeField] private Transform m_playerTrans = null;

    [Header("UI 연결")]
    [SerializeField] private InteractionPromptUI m_promptUI = null; 

    private Collider[] m_hitBuffer = new Collider[10];
    private IInteractable m_currentInteractable; 

    private void Start()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.OnInterectInput += TryInteract;
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.OnInterectInput -= TryInteract;
    }

    private void Update()
    {
        FindNearestInteractable();
    }

    private void FindNearestInteractable()
    {
        if (m_playerTrans == null) return;

        Vector3 center = m_playerTrans.position;
        int hitCount = Physics.OverlapSphereNonAlloc(center, m_interactDistance, m_hitBuffer, m_interactLayer, QueryTriggerInteraction.Collide);

        float minDistance = m_interactDistance;
        IInteractable nearestInteractable = null;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = m_hitBuffer[i];
            
            if (!hit.TryGetComponent(out IInteractable interactable))
                continue;

            float distance = Vector3.Distance(center, hit.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestInteractable = interactable;
            }
        }

        if (m_currentInteractable != nearestInteractable)
        {
            m_currentInteractable = nearestInteractable;

            if (m_currentInteractable != null)
            {
                m_promptUI?.Show(m_currentInteractable.PromptAnchor, m_currentInteractable.ActionText);
            }
            else
            {
                m_promptUI?.Hide();
            }
        }
    }

    private void TryInteract()
    {
        if (m_currentInteractable != null)
        {
            m_currentInteractable.Interact();
        }
    }
}