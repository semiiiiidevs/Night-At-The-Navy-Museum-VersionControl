using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("Data")]
    public DialogueData dialogueData;
    public QuizData quizData;

    [Header("Managers")]
    public UIManager uiManager;
    public MinigameManager minigameManager;

    [Header("UI Objects")]
    public GameObject dialoguePanel;
    public TMP_Text characterNameText;
    public TMP_Text dialogueText;
    public TMP_Text dialogueInstructions;
    public Image imageL;
    public Image imageR;
    public Button dialogueSkip;

    [Header("Quiz Elements")]
    public GameObject quizPanel;
    public GameObject quizButtonPrefab;
    public Question currentQuestion;
    public TMP_Text scoreText;

    public int quizLineNumber;
    public List<int> quizCheckpointLines;
    public bool[] quizOptionsSelected = new bool[4];

    public int minigameLineNumber;
    public List<int> minigameCheckpointLines;

    [Header("Values")]
    [SerializeField] private DialogueItem currentDialogue;
    [SerializeField] private DialogueUpdates currentUpdate;
    [SerializeField] private string currentLine;
    [SerializeField] private int currentLineNumber;
    [SerializeField] private int totalLineCount;
    [SerializeField] private bool inQuiz;
    [SerializeField] private bool inMinigame;
    [SerializeField] private int quizAttempt;
    [SerializeField] private int minigameAttempt;

    void Start()
    {
        dialogueData = Resources.Load<DialogueData>("DialogueData");
        quizData = Resources.Load<QuizData>("QuizData");

        if (dialogueData != null)
        {
            Debug.Log("Dialogue data loaded successfully");
        }
        else
        {
            Debug.LogError("Asset not found at specified path");
        }

        if (quizData != null)
        {
            Debug.Log("Quiz data loaded successfully");
        }
        else
        {
            Debug.LogError("Asset not found at specified path");
        }

        uiManager = GetComponent<UIManager>();
        minigameManager = GetComponent<MinigameManager>();

        dialogueSkip.onClick.AddListener(Continue);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartDialogue(int itemID)
    {
        SetQuiz(false);
        quizCheckpointLines.Clear();

        foreach (DialogueItem item in dialogueData.dialogues) 
        {
            if (item.objectID == itemID) 
            {
                currentDialogue = item;
                break;
            }
        }

        if(currentDialogue == null)
        {
            Debug.LogError("Dialogue not found");
            return;
        }

        currentLineNumber = 1;
        totalLineCount = currentDialogue.lines.Length;

        foreach (DialogueUpdates line in currentDialogue.updates)
        {
            if (line == null)
            {
                return;
            }

            if (line.quizCheckpoint)
            {
                quizCheckpointLines.Add(line.lineNumber);
            }

            if (line.enterQuiz)
            {
                quizLineNumber = line.lineNumber;
            }

            if (line.minigameCheckpoint)
            {
                minigameCheckpointLines.Add(line.lineNumber);
            }

            if (line.enterMinigame)
            {
                minigameLineNumber = line.lineNumber;
            }
        }

        /*
        dialogueInstructions.gameObject.SetActive(true);
        dialogueInstructions.text = "Tap anywhere to continue dialogue!";
        */

        CheckForUpdates();
    }

    public void Continue()
    {
        if (currentLineNumber == quizLineNumber) return;

        currentLineNumber++;

        if (currentLineNumber <= totalLineCount) 
        {
            CheckForUpdates();
        }
        else
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void AnswerQuiz(int lineNumber, bool isCorrect)
    {
        currentLineNumber = lineNumber;

        if (!isCorrect)
        {
            quizPanel.SetActive(false);

        }
        else
        {
            GameManager.Instance.npcClear = true;
            GameManager.Instance.score += GameManager.Instance.scoreRewards[quizAttempt];
            string updatedScore = GameManager.Instance.score.ToString();
            scoreText.text = updatedScore;

            uiManager.UpdateArrows();
        }

        CheckForUpdates();
    }

    public void AnswerMinigame(int lineNumber, bool isCorrect)
    {
        currentLineNumber = lineNumber;

        if (isCorrect)
        {
            GameManager.Instance.npcClear = true;
            GameManager.Instance.score += GameManager.Instance.scoreRewards[minigameAttempt];
            string updatedScore = GameManager.Instance.score.ToString();
            scoreText.text = updatedScore;

            uiManager.UpdateArrows();

        }

        CheckForUpdates();
    }

    private void ReturnToQuiz()
    {
        currentLineNumber = quizLineNumber;

        dialogueSkip.onClick.RemoveListener(ReturnToQuiz);
        dialogueSkip.onClick.AddListener(Continue);

        CheckForUpdates();
    }
    private void ReturnToMinigame()
    {
        currentLineNumber = minigameLineNumber;

        dialogueSkip.onClick.RemoveListener(ReturnToMinigame);
        dialogueSkip.onClick.AddListener(Continue);

        CheckForUpdates();
    }
    private void UpdateDialogueText()
    {

        currentLine = currentDialogue.lines[currentLineNumber - 1];

        dialogueText.text = currentLine;
    }

    private void UpdateSprites()
    {
        characterNameText.text = currentUpdate.characterName;

        SpritesUpd spriteUpd = currentUpdate.sprites;

        switch (spriteUpd)
        {
            case SpritesUpd.None:
                dialoguePanel.SetActive(false);
                imageL.gameObject.SetActive(false);
                imageR.gameObject.SetActive(false);
                break;

            case SpritesUpd.Left:
                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(true);
                imageR.gameObject.SetActive(false);

                imageL.sprite = currentUpdate.spriteL;
                break;

            case SpritesUpd.Right:
                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(false);
                imageR.gameObject.SetActive(true);

                imageR.sprite = currentUpdate.spriteR;
                break;

            case SpritesUpd.Both:
                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(true);
                imageR.gameObject.SetActive(true);

                imageL.sprite = currentUpdate.spriteL;
                imageR.sprite = currentUpdate.spriteR;
                break;
        }
    }

    private void CheckForUpdates()
    {
        currentUpdate = null;
        UpdateDialogueText();

        if (currentLineNumber == totalLineCount)
        {
            //dialogueInstructions.text = "Tap anywhere to exit dialogue!";
        }

        foreach (DialogueUpdates item in currentDialogue.updates)
        {
            if (item.lineNumber == currentLineNumber)
            {
                currentUpdate = item;
                break;
            }
        }

        if (currentUpdate == null)
        {
            return;
        }
        else
        {
            UpdateSprites();

            if (currentUpdate.enterQuiz)
            {
                SetQuiz(true);
                //dialogueInstructions.gameObject.SetActive(false);
                return;
            }
            else if (currentUpdate.returnToQuiz)
            {
                dialogueSkip.onClick.RemoveListener(Continue);
                dialogueSkip.onClick.AddListener(ReturnToQuiz);
                return;
            }
            else if (currentUpdate.inQuiz)
            {
                return;
            }
            else
            {
                SetQuiz(false);
            }

            if (currentUpdate.enterMinigame)
            {
                SetMinigame(true);
            }
            else if (currentUpdate.returnToMinigame)
            {
                dialogueSkip.onClick.RemoveListener(Continue);
                dialogueSkip.onClick.AddListener(ReturnToMinigame);
                return;
            }
            else if (currentUpdate.inMinigame)
            {
                return;
            }
            else
            {
                SetMinigame(false);
            }
        }
    }

    private void SetQuiz(bool state)
    {
        quizPanel.SetActive(state);

        if (state && !inQuiz)
        {
            quizAttempt = 0;

            for (int i = 0; i < 4; i++)
            {
                quizOptionsSelected[i] = false;
                Debug.Log(i + 1);
            }

            CreateQuizOptions(currentUpdate.quizID);
        }

        inQuiz = state;
    }

    private void SetMinigame(bool state)
    {
        if (state && !inMinigame)
        {
            minigameAttempt = 0;
            minigameManager.MinigameSetup(currentUpdate.minigameID);
        }

        inMinigame = state;
        minigameManager.SetMinigamePanel(state);
    }

    private void CreateQuizOptions(int quizID)
    {
        Debug.Log(quizID);

        List<string> options = new List<string>();

        foreach(Question q in quizData.questions)
        {
            if(q.quizID == quizID)
            {
                currentQuestion = q;
            }
        }

        if (currentQuestion == null) 
        {
            return;
        }

        options.Add(currentQuestion.correctAnswer);

        foreach(string optionW in currentQuestion.wrongAnswer)
        {
            options.Add(optionW);
        }

        for (int i = options.Count - 1; i > 0; i--)
        {
            // Random.Range with integers has an inclusive min and exclusive max
            int randomIndex = Random.Range(0, i + 1);

            // Swap the elements
            string temp = options[i];
            options[i] = options[randomIndex];
            options[randomIndex] = temp;
        }

        Vector2[] quizOptionsCoordinates = new Vector2[]
        {
            new Vector2(-530, 240),
            new Vector2(-10, 240),
            new Vector2(-530, 30),
            new Vector2(-10, 30),
        };

        for (int i = 0; i < 4; i++)
        {
            GameObject container = Instantiate(quizButtonPrefab, quizPanel.transform);

            container.transform.SetParent(quizPanel.transform, false);

            QuizOptionContainer optionData = container.GetComponent<QuizOptionContainer>();

            optionData.buttonID = i;
            
            bool interacted = optionData.hasBeenInteracted;
            quizOptionsSelected[i] = interacted;

            Button containerBtn = container.GetComponent<Button>();

            if (options[i] == currentQuestion.correctAnswer)
            {
                containerBtn.onClick.AddListener(() => SelectOptionQuiz(true));
            }
            else
            {
                containerBtn.onClick.AddListener(() => SelectOptionQuiz(false));
            }

            TMP_Text containerText = container.GetComponentInChildren<TMP_Text>();
            containerText.text = options[i];

            RectTransform containerRectTransform = container.GetComponent<RectTransform>();

            containerRectTransform.anchoredPosition =  quizOptionsCoordinates[i];
        }
    }

    private void SelectOptionQuiz(bool isCorrect)
    {
        if (isCorrect)
        {
            quizPanel.SetActive(false);

            //dialogueInstructions.gameObject.SetActive(true);
            AnswerQuiz(currentUpdate.quizCompleteLine, true);
        }
        else
        {
            quizAttempt++;
            AnswerQuiz(quizCheckpointLines[quizAttempt - 1], false);

            Debug.Log("theres a bomb under your bed");
        }
    }

    public void SelectOptionMinigame(bool isCorrect)
    {
        if (isCorrect)
        {
            AnswerMinigame(currentUpdate.minigameCompleteLine, true);
        }
        else
        {
            minigameAttempt++;
            AnswerMinigame(minigameCheckpointLines[minigameAttempt - 1], false);
        }
    }
}