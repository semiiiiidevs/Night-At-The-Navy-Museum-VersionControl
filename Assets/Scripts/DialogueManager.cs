using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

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
    public GameObject textContainerCenter;
    public GameObject textContainerLeft;

    public TMP_Text dialogueInstructions;
    public Image imageL;
    public Image imageR;
    public Image imageC;
    public Button dialogueSkip;

    [Header("Quiz Elements")]
    public GameObject quizPanel;
    public GameObject quizButtonPrefab;
    public Quiz currentQuiz;
    public Questions currentQuestion;
    public Questions[] questionList;
    public List<bool> questionAnswered;
    public bool enteringNextQuestion;
    public int questionNum;
    public TMP_Text scoreText;

    public int quizLineNumber;
    public List<int> quizCheckpointLines;
    public bool[] quizOptionsSelected = new bool[4];

    [Header("Minigame Elements")]
    public int minigameLineNumber;
    public List<int> minigameCheckpointLines;

    [Header("Values")]

    [SerializeField] private DialogueItem currentDialogue;
    [SerializeField] private DialogueUpdates currentUpdate;
    [SerializeField] private string currentLine;
    [SerializeField] private int currentLineNumber;
    [SerializeField] private int totalLineCount;

    [SerializeField] private GameObject currentTextAlignment;
    [SerializeField] private TMP_Text currentHeader;
    [SerializeField] private TMP_Text currentText;

    [SerializeField] private bool inQuiz;
    [SerializeField] private bool inMinigame;
    [SerializeField] private int quizAttempt;
    [SerializeField] private int minigameAttempt;

    private void Awake()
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
    }
    void Start()
    {

        dialogueSkip.onClick.AddListener(Continue);
    }

    public bool StartDialogueRoom(Vector2Int roomID)
    {
        currentDialogue = null;

        foreach (DialogueItem item in dialogueData.dialogues)
        {
            if (item.roomID == roomID)
            {
                currentDialogue = item;
                break;
            }
        }

        if (currentDialogue == null)
        {
            Debug.LogError("Dialogue not found");
            return false;
        }

        currentLineNumber = 1;
        totalLineCount = currentDialogue.lines.Length;

        if (totalLineCount == 0)
        {
            Debug.LogError("Dialogue has no lines");
            return false;
        }

        CheckForUpdates();

        return true;
    }

    public bool StartDialogueItem(int itemID)
    {
        //ToggleQuiz(false);
        quizCheckpointLines.Clear();
        currentDialogue = null;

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
            return false;
        }

        currentLineNumber = 1;
        totalLineCount = currentDialogue.lines.Length;

        if (totalLineCount == 0)
        {
            Debug.LogError("Dialogue has no lines");
            return false;
        }

        //foreach (DialogueUpdates line in currentDialogue.updates)
        //{
        //    if (line.quizCheckpoint)
        //    {
        //        quizCheckpointLines.Add(line.lineNumber);
        //    }

        //    if (line.enterQuiz)
        //    {
        //        quizLineNumber = line.lineNumber;
        //    }

        //    if (line.minigameCheckpoint)
        //    {
        //        minigameCheckpointLines.Add(line.lineNumber);
        //    }

        //    if (line.enterMinigame)
        //    {
        //        minigameLineNumber = line.lineNumber;
        //    }
        //}

        for (int i = 0; i < currentDialogue.lines.Length; i++)
        {
            DialogueUpdates line = currentDialogue.updates[i];

            if (line.quizCheckpoint)
            {
                quizCheckpointLines.Add(i + 1);
            }

            if (line.enterQuiz)
            {
                quizLineNumber = i + 1;
            }

            if (line.minigameCheckpoint)
            {
                minigameCheckpointLines.Add(i + 1);
            }

            if (line.enterMinigame)
            {
                minigameLineNumber = i + 1;
            }
        }

        /*
        dialogueInstructions.gameObject.SetActive(true);
        dialogueInstructions.text = "Tap anywhere to continue dialogue!";
        */

        CheckForUpdates();

        return true;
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
            Vector2Int tutorial = new Vector2Int(1, 1);

            if (currentDialogue.dialogueType == DialogueType.Quiz && GameManager.Instance.npcClear)
            {
                GameManager.Instance.EndLevel();
            }
            else if (currentDialogue.objectID == 0)
            {
                GameManager.Instance.tutorialClear = true;
                uiManager.scorePanel.SetActive(true);
                uiManager.UpdateArrows();
            }
            else if (currentDialogue.roomID == tutorial)
            {
                uiManager.notebookTutorial.SetActive(true);
            }
        }
    }

    public void AnswerQuiz(int lineNumber, bool isCorrect, bool quizComplete)
    {
        currentLineNumber = lineNumber;

        if (isCorrect)
        {
            GameManager.Instance.score += GameManager.Instance.scoreRewards[quizAttempt];
            uiManager.UpdateScore();
        }
        if (quizComplete)
        {
            GameManager.Instance.npcClear = true;
            uiManager.UpdateArrows();
        }

        CheckForUpdates();
    }

    public void AnswerMinigame(int lineNumber, bool isCorrect)
    {
        currentLineNumber = lineNumber;

        if (isCorrect)
        {
            GameManager.Instance.minigameClear = true;
            GameManager.Instance.score += GameManager.Instance.scoreRewards[minigameAttempt];

            uiManager.UpdateScore();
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
        SpritesUpd spriteUpd = currentUpdate.sprites;

        if (spriteUpd == SpritesUpd.Center)
        {
            currentTextAlignment = textContainerCenter;
            textContainerLeft.SetActive(false);
        }
        else
        {
            currentTextAlignment = textContainerLeft;
            textContainerCenter.SetActive(false);
        }

        currentTextAlignment.SetActive(true);

        if (currentLineNumber == quizLineNumber && currentQuestion != null)
        {
            currentLine = currentQuestion.questionStatement;
        }
        else
        {
            currentLine = currentDialogue.lines[currentLineNumber - 1];
        }

        Transform headerTransform = currentTextAlignment.transform.Find("Header");
        Transform textTransform = currentTextAlignment.transform.Find("Text");

        currentHeader = headerTransform.GetComponent<TMP_Text>();
        currentText = textTransform.GetComponent<TMP_Text>();

        currentHeader.text = currentUpdate.header;
        currentText.text = currentLine;
    }

    private void UpdateSprites()
    {
        SpritesUpd spriteUpd = currentUpdate.sprites;

        switch (spriteUpd)
        {
            case SpritesUpd.None:
                currentTextAlignment = textContainerLeft;

                dialoguePanel.SetActive(false);
                imageL.gameObject.SetActive(false);
                imageR.gameObject.SetActive(false);
                imageC.gameObject.SetActive(false);
                break;

            case SpritesUpd.Left:
                currentTextAlignment = textContainerLeft;

                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(true);
                imageR.gameObject.SetActive(false);
                imageC.gameObject.SetActive(false);

                imageL.sprite = currentUpdate.spriteL;
                break;

            case SpritesUpd.Right:
                currentTextAlignment = textContainerLeft;

                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(false);
                imageR.gameObject.SetActive(true);
                imageC.gameObject.SetActive(false);

                imageR.sprite = currentUpdate.spriteR;
                break;

            case SpritesUpd.Center:
                currentTextAlignment = textContainerCenter;

                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(false);
                imageR.gameObject.SetActive(false);
                imageC.gameObject.SetActive(true);

                imageC.sprite = currentUpdate.spriteC;
                break;

            case SpritesUpd.Both:
                currentTextAlignment = textContainerLeft;

                dialoguePanel.SetActive(true);
                imageL.gameObject.SetActive(true);
                imageR.gameObject.SetActive(true);
                imageC.gameObject.SetActive(false);

                imageL.sprite = currentUpdate.spriteL;
                imageR.sprite = currentUpdate.spriteR;
                break;
        }

    }

    private void CheckForUpdates()
    {
        currentUpdate = null;

        //foreach (DialogueUpdates item in currentDialogue.updates)
        //{
        //    if (item.lineNumber == currentLineNumber)
        //    {
        //        currentUpdate = item;
        //        break;
        //    }
        //}

        DialogueUpdates item = currentDialogue.updates[currentLineNumber - 1];

        if (item == null)
        {
            Debug.Log("Line not found");
            return;
        }
        else
        {
            currentUpdate = item;

            UpdateSprites();
            UpdateDialogueText();

            if (currentUpdate.enterQuiz)
            {
                ToggleQuiz(true);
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
                ToggleQuiz(false);
            }

            if (currentUpdate.enterMinigame)
            {
                ToggleMinigame(true);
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
                ToggleMinigame(false);
            }
        }
    }

    private void ToggleQuiz(bool state)
    {
        quizPanel.SetActive(state);

        if (state && !inQuiz)
        {
            quizAttempt = 0;
            enteringNextQuestion = false;

            for (int i = 0; i < 4; i++)
            {
                quizOptionsSelected[i] = false;
            }

            FetchQuizData(currentUpdate.quizID);
        }
        else if (inQuiz && enteringNextQuestion)
        {
            quizAttempt = 0;
            enteringNextQuestion = false;

            for (int i = 0; i < 4; i++)
            {
                quizOptionsSelected[i] = false;
            }

            SelectQuestion(questionList);
        }

        if (state)
        {
            string updatedScore = GameManager.Instance.scoreRewards[quizAttempt].ToString();
            scoreText.text = updatedScore;
        }

        inQuiz = state;
    }

    private void ToggleMinigame(bool state)
    {
        if (state && !inMinigame)
        {
            minigameAttempt = 0;
            minigameManager.MinigameSetup(currentUpdate.minigameID);
        }

        inMinigame = state;
        minigameManager.SetMinigamePanel(state);
    }

    private void FetchQuizData(int quizID)
    {
        List<string> options = new List<string>();

        foreach (Quiz q in quizData.quizList)
        {
            if (q.quizID == quizID)
            {
                currentQuiz = q;
            }
        }

        if (currentQuiz == null)
        {
            Debug.LogError("Quiz ID not found");
            return;
        }
        else
        {
            questionList = currentQuiz.questionList;
            questionAnswered.Clear();

            for(int i = 0; i < questionList.Length; i++)
            {
                questionAnswered.Add(false);
            }

            bool checkQN = CheckQuestionList(questionList);

            if (!checkQN) SelectQuestion(questionList);
        }
    }

    private bool CheckQuestionList(Questions[] qns)
    {
        bool allQuestionsAnswered = true;

        for (int i = 0; i < qns.Length; i++)
        {
            if (!questionAnswered[i])
            {
                allQuestionsAnswered = false;
            }
        }

        return allQuestionsAnswered;
    }

    private void SelectQuestion(Questions[] qns)
    {
        List<string> options = new List<string>();

        while (true)
        {
            int qNum = Random.Range(0, qns.Length);

            if (!questionAnswered[qNum])
            {
                currentQuestion = questionList[qNum];
                questionNum = qNum;
                break;
            }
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

        currentText.text = currentQuestion.questionStatement;
    }

    private void SelectOptionQuiz(bool isCorrect)
    {
        quizPanel.SetActive(false);

        if (isCorrect)
        {
            questionAnswered[questionNum] = true;

            bool allQuestionsAnswered = CheckQuestionList(questionList);
            enteringNextQuestion = !allQuestionsAnswered;

            if (allQuestionsAnswered)
            {
                AnswerQuiz(currentUpdate.quizCompleteLine, true, true);
            }
            else
            {
                AnswerQuiz(currentUpdate.nextQuestionLine, true, false);
            }
        }
        else
        {
            quizAttempt++;
            AnswerQuiz(quizCheckpointLines[quizAttempt - 1], false, false);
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