using System;
using UnityEngine;

[CreateAssetMenu(fileName = "QuizData", menuName = "Scriptable Objects/QuizData")]
public class QuizData : ScriptableObject
{
    public Quiz[] quizList;
}

[Serializable]
public class Quiz
{
    [Header("Quiz ID")]
    public int quizID;

    [Header("Questions")]
    public Questions[] questionList;
}

[Serializable]

public class Questions 
{
    [Header("Questions")]
    public string questionStatement;

    [Header("Options")]
    public string correctAnswer;
    public string[] wrongAnswer;
}
