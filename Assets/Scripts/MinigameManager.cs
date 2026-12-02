using UnityEngine;
using UnityEngine.UI;

public class MinigameManager : MonoBehaviour
{
    [Header("Data")]
    public MinigameData minigameData;

    [Header("References")]
    public GameObject minigamePanel;
    public Transform panelContainer;

    public DialogueManager dialogueManager;


    [Header("Values")]
    public int minigameID;
    public Minigame currentMinigame;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minigameData = Resources.Load<MinigameData>("MinigameData");

        if (minigameData != null)
        {
            Debug.Log("Minigame data loaded successfully");
        }
        else
        {
            Debug.LogError("Asset not found at specified path");
        }

        dialogueManager = GetComponent<DialogueManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MinigameSetup(int gameID)
    {
        bool gameFound = false;

        foreach (Minigame games in minigameData.minigames)
        {
            if (games.gameID == gameID)
            {
                minigameID = gameID;
                currentMinigame = games;
                gameFound = true;
                break;
            }
        }

        if (!gameFound)
        {
            Debug.LogError("Game ID not found");
            return;
        }

        int artifactCount = currentMinigame.items.Length;
        int alteredArtifact = Random.Range(0, artifactCount);

        for (int i = 0; i < artifactCount; i++) 
        {
            MinigameItem item = currentMinigame.items[i];

            GameObject container = Instantiate(item.itemPrefab, panelContainer, false);
            Debug.Log("Object instantiated");

            Button btn = container.GetComponent<Button>();
            RectTransform btnPos = btn.GetComponent<RectTransform>();
            Image btnImage = container.GetComponent<Image>();
            MinigameOptionContainer btnBehaviour = container.AddComponent<MinigameOptionContainer>();

            btnPos.localScale = Vector3.one;
            btnPos.anchoredPosition = item.position;

            if (i == alteredArtifact)
            {
                btn.onClick.AddListener(CorrectAnswer);

                btnImage.sprite = item.spriteAltered;
            }
            else
            {
                btn.onClick.AddListener(WrongAnswer);

                btnImage.sprite = item.spriteNormal;
            }

            btn.onClick.AddListener(btnBehaviour.Select);
        }

        //the brain eating amoeabas are here

        minigamePanel.SetActive(true);
    }

    public void SetMinigamePanel(bool state)
    {
        minigamePanel.SetActive(state);
    }

    public void WrongAnswer()
    {
        Debug.Log("Wrong");
        SetMinigamePanel(false);
        dialogueManager.SelectOptionMinigame(false); 
    }

    public void CorrectAnswer()
    {
        Debug.Log("Correct");
        SetMinigamePanel(false);
        dialogueManager.SelectOptionMinigame(true);
    }
}
