using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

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
        UpdateArrows();

        //arrowLBtn.onClick.RemoveAllListeners();
        //arrowRBtn.onClick.RemoveAllListeners();

        //arrowLBtn.onClick.AddListener();
        //arrowLBtn.onClick.AddListener();

        dialogueManager = GetComponent<DialogueManager>();
        minigameManager = GetComponent<MinigameManager>();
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

    public void UpdateArrows()
    {
        arrowLObj.SetActive(true);
        arrowRObj.SetActive(true);

        if (GameManager.Instance.currentLevelArea == 1)
        {
            arrowLObj.SetActive(false);
        }

        else if (GameManager.Instance.currentLevelArea == GameManager.Instance.currentLevelAreaCount && !GameManager.Instance.currentLevelClear && !GameManager.Instance.npcClear )
        {
            arrowRObj.SetActive(false);
        }
    }

    public void OpenDialogue(int itemID)
    {
        dialoguePanel.SetActive(true);
        dialogueManager.StartDialogue(itemID);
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
