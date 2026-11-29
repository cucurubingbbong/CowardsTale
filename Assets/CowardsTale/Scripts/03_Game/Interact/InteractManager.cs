using UnityEngine;

public class InteractManager : MonoBehaviour
{
    /// <summary>
    /// 상호작용 가능한 최대 거리
    /// </summary>
    [Header("상호작용 설정")]
    [SerializeField] private float m_interactDistance = 3f;

    /// <summary>
    /// 상호작용 가능한 레이어
    /// </summary>
    [SerializeField] private LayerMask m_interactLayer = 5;

    /// <summary>
    /// 월드 플레이어 오브젝트 위치
    /// </summary>
    [SerializeField] private Transform m_playerTrans = null;

    /// <summary>
    /// 탐색용 상호작용한 물체 저장하는 버퍼
    /// </summary>

    private Collider[] m_hitBuffer = new Collider[10];
    private Collider m_nearestTarget;


    private void Awake()
    {

    }

    private void Start()
    {
        InputManager.Instance.OnInterectInput += TryInteract;
    }

    private void Update()
    {
        FindNearestInteractable();
        // 월드 UI 업데이트
    }

    private void FindNearestInteractable()
    {
        Vector3 center = m_playerTrans.position;

        int hitCount = Physics.OverlapSphereNonAlloc(center,m_interactDistance,m_hitBuffer,m_interactLayer, QueryTriggerInteraction.Collide);

        float minDistance = m_interactDistance;
        m_nearestTarget = null;
        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = m_hitBuffer[i];
            float distance = Vector3.Distance(center, hit.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                m_nearestTarget = hit;
            }
        }
    }

    private void TryInteract()
    {
        if(m_nearestTarget.TryGetComponent(out IInteractable interactable)) interactable.Interact();
    }
}
