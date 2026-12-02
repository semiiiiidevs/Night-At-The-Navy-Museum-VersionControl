using System;
using UnityEngine;

public enum SpritesUpd
{
    None,
    Left,
    Right,
    Both
}

[CreateAssetMenu(fileName = "DialogueData", menuName = "Scriptable Objects/DialogueData")]
public class DialogueData : ScriptableObject
{
    public DialogueItem[] dialogues;
}

[Serializable]
public class DialogueItem
{
    [Header("Object ID")]
    public int objectID;

    [Header("Lines")]
    public string[] lines;

    [Header("Updates")]
    public DialogueUpdates[] updates;
}

[Serializable]
public class DialogueUpdates
{
    [Header("Update Data")]
    public int lineNumber;
    public string characterName;

    [Header("Quiz")]
    public bool enterQuiz;
    public bool quizCheckpoint;
    public bool returnToQuiz;
    public bool inQuiz;
    public int quizID;
    public int quizCompleteLine;

    [Header("Minigame")]
    public bool enterMinigame;
    public bool minigameCheckpoint;
    public bool returnToMinigame;
    public bool inMinigame;
    public int minigameID;
    public int minigameCompleteLine;

    [Header("Images")]
    public SpritesUpd sprites;
    public Sprite spriteL;
    public Sprite spriteR;
}