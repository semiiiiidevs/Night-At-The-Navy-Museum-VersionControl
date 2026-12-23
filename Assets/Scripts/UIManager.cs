using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Navigation Buttons")]
    public Button arrowLBtn;
    public Button arrowRBtn;

    [Header("UI Objects")]
    public GameObject arrowLObj;
    public GameObject arrowRObj;

    public GameObject itemContainer;
    public Transform notebookContentParent;

    public GameObject notebookTutorial;

    public GameObject scorePanel;
    public GameObject dialoguePanel;
    public GameObject minigamePanel;
    public GameObject levelEndPanel;
    public GameObject pausePanel;

    public DialogueManager dialogueManager;
    public MinigameManager minigameManager;

    private void OnEnable()
    {
        GameManager.OnLevelStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        GameManager.OnLevelStateChanged -= HandleGameStateChanged;
    }

    private void Start()
    {
        dialogueManager = GetComponent<DialogueManager>();
        minigameManager = GetComponent<MinigameManager>();

        UpdateArrows();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void HandleGameStateChanged(GameManager.LevelState state)
    {
        // Activates the panel only when the state is Finished
        bool isFinished = (state == GameManager.LevelState.Finished);

        switch (state)
        {
            case GameManager.LevelState.Playing:
                levelEndPanel.SetActive(false);
                pausePanel.SetActive(false);
                break;
            case GameManager.LevelState.Finished:
                levelEndPanel.SetActive(true);
                pausePanel.SetActive(false);
                break;
            case GameManager.LevelState.Paused:
                levelEndPanel.SetActive(false);
                pausePanel.SetActive(true);
                break;
        }
    }
    public void UpdateScore()
    {
        Transform scoreValueText = scorePanel.transform.Find("ScoreValue");
        TMP_Text scoreValue = scoreValueText.gameObject.GetComponent<TMP_Text>();

        scoreValue.text = GameManager.Instance.score.ToString();

    }

    public void UpdateArrows()
    {
        arrowLObj.SetActive(true);
        arrowRObj.SetActive(true);

        int floor = GameManager.Instance.currentLevel;
        int currentRoom = GameManager.Instance.currentLevelRoom;

        if (currentRoom == 1)
        {
            arrowLObj.SetActive(false);

            if (!GameManager.Instance.tutorialClear)
            {
                arrowRObj.SetActive(false);
            }
        }
        else if (currentRoom == GameManager.Instance.currentRoomCount)
        {
            arrowRObj.SetActive(false);
        }
        else if (currentRoom == GameManager.Instance.minigameArea && !GameManager.Instance.minigameClear)
        {
            arrowRObj.SetActive(false);
        }

        bool roomCheck = GameManager.Instance.CheckForInteraction(currentRoom);

        if (roomCheck)
        {
            OpenDialogueRoom(new Vector2Int(floor, currentRoom));
        }
    }

    public void OpenDialogueItem(int itemID)
    {
        bool dialogueCheck = dialogueManager.StartDialogueItem(itemID);

        if (dialogueCheck)
        {
            dialoguePanel.SetActive(true);
        }
    }

    public void OpenDialogueRoom(Vector2Int roomID)
    {
        bool dialogueCheck = dialogueManager.StartDialogueRoom(roomID);

        if (dialogueCheck)
        {
            dialoguePanel.SetActive(true);
        }
    }

    public void OpenMinigame(int minigameID)
    {
        minigamePanel.SetActive(true);
        minigameManager.MinigameSetup(minigameID);
    }

    public void ShowItemInformationList()
    {
        List<int> objectIDList = GameManager.Instance.collectedObjectIDList;

        if (objectIDList.Count > 0)
        {
            foreach (int objectID in objectIDList)
            {
                GameObject obj = Instantiate(itemContainer, notebookContentParent);
                ItemContainer container = obj.GetComponent<ItemContainer>();
                
                container.Initialize(objectID);
            }
        }
    }
// hi its me ngokgin conspicuosbird
    public void HideItemInformationList()
    {
        List<int> objectIDList = GameManager.Instance.collectedObjectIDList;

        if (objectIDList.Count > 0)
        {
            foreach (Transform child in notebookContentParent)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
