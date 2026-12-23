using System;
using UnityEngine;

public enum SpritesUpd
{
    None,
    Left,
    Right,
    Center,
    Both
}

public enum DialogueType
{
    Room,
    Item,
    Minigame,
    Quiz,
}

[CreateAssetMenu(fileName = "DialogueData", menuName = "Scriptable Objects/DialogueData")]
public class DialogueData : ScriptableObject
{
    public DialogueItem[] dialogues;
}

[Serializable]
public class DialogueItem
{
    [Header("Dialogue Type")]
    public DialogueType dialogueType;

    //Information
    public Vector2Int roomID;
    public int objectID;

    [Header("Lines")]
    [TextArea(2, 4)]
    public string[] lines;

    [Header("Updates")]
    public DialogueUpdates[] updates;
}

[Serializable]
public class DialogueUpdates
{
    //Updates
    public int lineNumber;
    public string header;

    //Quiz
    public bool enterQuiz;
    public bool quizCheckpoint;
    public bool returnToQuiz;
    public bool inQuiz;
    public int quizID;
    public int nextQuestionLine;
    public int quizCompleteLine;

    //Minigame
    public bool enterMinigame;
    public bool minigameCheckpoint;
    public bool returnToMinigame;
    public bool inMinigame;
    public int minigameID;
    public int minigameCompleteLine;

    //Sprites
    public SpritesUpd sprites;
    public Sprite spriteL;
    public Sprite spriteR;
    public Sprite spriteC;
}