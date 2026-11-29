
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("저장 슬롯 선택창")]
    [SerializeField] private GameObject saveSlotPanel;

    [Header("슬롯 선택 제목")]
    [SerializeField] private TMP_Text slotTitle;

    // 현재 선택한 슬롯 번호
    private int selectedSlot = -1;

    // 프롤로그 씬에서도 확인할 수 있는 슬롯 번호
    public static int CurrentNewGameSlot { get; private set; } = -1;

    void Start()
    {
        // 게임 시작 시 슬롯 선택창 숨기기
        if (saveSlotPanel != null)
        {
            saveSlotPanel.SetActive(false);
        }
    }

    // 새 게임 버튼
    public void OpenSaveSlots()
    {
        selectedSlot = -1;

        if (slotTitle != null)
        {
            slotTitle.text = "새 게임 슬롯 선택";
        }

        if (saveSlotPanel != null)
        {
            saveSlotPanel.SetActive(true);
        }
    }

    // 슬롯 선택창 닫기
    public void CloseSaveSlots()
    {
        if (saveSlotPanel != null)
        {
            saveSlotPanel.SetActive(false);
        }
    }

    // 슬롯 1~5 선택
    public void SelectNewGameSlot(int slotNumber)
    {
        // 슬롯 번호 확인
        if (slotNumber < 1 || slotNumber > 5)
        {
            Debug.LogWarning("잘못된 슬롯 번호입니다.");
            return;
        }

        // 프롤로그 씬 존재 여부 확인
        if (!Application.CanStreamedLevelBeLoaded(SceneName.Prologue))
        {
            Debug.LogWarning("PrologueScene을 찾을 수 없습니다.");
            return;
        }

        // 선택한 슬롯 번호 저장
        selectedSlot = slotNumber;
        CurrentNewGameSlot = slotNumber;

        Debug.Log("새 게임 시작 - 슬롯 " + selectedSlot);

        // 프롤로그 씬으로 이동
        //CowardsTale.CowardsTaleGame.PendingSlot = slotNumber;
        //CowardsTale.CowardsTaleGame.Loading = false;
        GameSceneManager.Instance.LoadScene(SceneName.Prologue);
    }

    // 게임 종료
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
