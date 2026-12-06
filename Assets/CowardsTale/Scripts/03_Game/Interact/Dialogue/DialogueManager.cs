
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("설정")]
    //[SerializeField] private GameOptionSettings gameOptionSettings;

    [Header("노드 설정")]
    public DialogueNode currentNode;

    [Header("UI 설정")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private Button[] choiceButtons = new Button[3];

    [Header("캐릭터 연출 설정")]
    // 캐릭터 배치 및 연출을 관리하는 컴포넌트
    [SerializeField] private DialogueCharacterStage m_characterStage;

    [Header("대사 관련 변수들")]
    public int index = 0;
    public bool isSkip = false;
    [SerializeField] private bool typeisEnd = false;

    private Coroutine typingCoroutine;

    private void OnEnable()
    {
        EventBus.Subscribe<DialogueNode>(StartDialogue);
        InputManager.Instance.OnDialogueInput += NextDialogue;
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<DialogueNode>(StartDialogue);
        InputManager.Instance.OnDialogueInput -= NextDialogue;
    }

    private void InitCharData(CharacterData characterData)
    {
        characterData.Init();
    }

    private void EnterNode(DialogueNode node)
    {
        if (node == null || node.dialogueArray == null || node.dialogueArray.Length == 0)
        {
            Debug.LogWarning($"재생할 대사가 없습니다. 노드: {(node != null ? node.name : "없음")}", this);
            EndDialogue();
            return;
        }

        currentNode = node;
        index = 0;
        typeisEnd = true;
        choicePanel.SetActive(false);
        DisplayDialogue(node.dialogueArray[0]);
    }

    /// <summary>
    /// 대화 시작
    /// </summary>
    private void StartDialogue(DialogueNode node)
    {
        if (nameText == null || dialogueText == null || backgroundImage == null || choicePanel == null)
        {
            Debug.LogError("대화 UI의 이름, 본문, 배경 또는 선택지 패널 연결이 누락됐습니다.", this);
            EndDialogue();
            return;
        }

        if (m_characterStage != null) m_characterStage.ClearCharacters();

        EnterNode(node);
    }

    private void EndDialogue()
    {
        currentNode = null;
        index = 0;
        typeisEnd = false;

        // UI 초기화
        nameText.text = "";
        dialogueText.text = "";
        backgroundImage.sprite = null;

        // 현재 등장 중인 모든 캐릭터 초기화
        if (m_characterStage != null)
        {
            m_characterStage.ClearCharacters();
        }

        foreach (Button button in choiceButtons)
        {
            button.gameObject.SetActive(false);
        }
        InputManager.Instance.CurrentState = InputState.Game;
        UIManager.Instance.Hide("Dialogue");
    }

    /// <summary>
    /// 다음 대사로 이동
    /// </summary>
    private void NextDialogue()
    {
        if (currentNode == null || currentNode.dialogueArray == null || currentNode.dialogueArray.Length == 0)
            return;

        // 1. 타이핑이 끝나지 않았으면 현재 대사를 즉시 완성
        if (!typeisEnd)
        {
            Debug.Log("타이핑이 끝나지 않았습니다.");

            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }

            dialogueText.text = currentNode.dialogueArray[index].dialogueText;
            typeisEnd = true;
            return;
        }

        // 2. 타이핑이 끝난 상태면 다음 대사로 이동
        if (index < currentNode.dialogueArray.Length - 1)
        {
            index++;
            Debug.Log("다음 대사로 이동합니다.");
            DisplayDialogue(currentNode.dialogueArray[index]);
        }
        else
        {
            // 3. 현재 노드의 마지막 대사까지 끝났으면 다음 노드로 이동
            DisplayChoices(); // 선택지가 있는 경우 선택지 표시, 없으면 다음 노드로 이동
        }
    }

    /// <summary>
    /// 다음 노드로 이동
    /// </summary>
    private void NextNode()
    {
        DialogueNode next = currentNode != null ? currentNode.GetNextNode() : null;
        if (next == null)
        {
            EndDialogue(); // 마지막 노드의 정상 종료
            return;
        }

        EnterNode(next);
    }

    /// <summary>
    /// 대사 데이터를 UI에 표시
    /// </summary>
    private void DisplayDialogue(DialogueData data)
    {
        CharacterData speaker = data.characterData;
        nameText.text = speaker != null ? speaker.characterName : string.Empty;
        backgroundImage.sprite = data.backgroundImage;

        if (m_characterStage != null) m_characterStage.ApplyDialogue(data);

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(data.dialogueText ?? string.Empty));
    }

    /// <summary>
    /// 타이핑 효과
    /// </summary>
    private IEnumerator TypeText(string text)
    {
        typeisEnd = false;
        dialogueText.text = "";

        foreach (char letter in text)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(0.15f);
            //yield return new WaitForSeconds(gameOptionSettings.textSpeed);
        }

        typeisEnd = true;
        typingCoroutine = null;

        /// 자동 재생 모드가 활성화된 경우 일정 시간 후 다음 대사로 이동
        // if(gameOptionSettings.isAutoPlayEnabled)
        // {
        //     yield return new WaitForSeconds(gameOptionSettings.autoPlayDelay);
        //     NextDialogue();
        // }
    }

    /// <summary>
    /// 선택지 표시
    /// </summary>
    private void DisplayChoices()
    {
        if (currentNode.hasChoices)
        {
            choicePanel.gameObject.SetActive(true);
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                if (i < currentNode.choiceArray.Length)
                {
                    choiceButtons[i].gameObject.SetActive(true);
                    choiceButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = currentNode.choiceArray[i].choiceText;
                    int choiceIndex = i; // 클로저 문제 방지
                    choiceButtons[i].onClick.RemoveAllListeners();
                    choiceButtons[i].onClick.AddListener(() => OnChoiceSelected(choiceIndex));
                }
                else
                {
                    choiceButtons[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            foreach (Button button in choiceButtons)
            {
                button.gameObject.SetActive(false);
            }
            NextNode(); // 선택지가 없는 경우 다음 노드로 자동 이동
        }
    }

    /// <summary>
    /// 선택지 선택 시 호출되는 메서드
    /// </summary>
    /// <param name="choiceIndex">선택된 선택지의 인덱스</param>
    private void OnChoiceSelected(int choiceIndex)
    {
        if (currentNode == null || !currentNode.hasChoices) return;

        ChoiceData[] choices = currentNode.choiceArray;

        if (choiceIndex < 0 || choiceIndex >= choices.Length) return;

        EnterNode(choices[choiceIndex].nextNode);
    }

    // 스킵 기능은 추후 추가

    // 로그 기능은 추후 추가
}
