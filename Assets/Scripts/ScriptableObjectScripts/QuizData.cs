using System;
using UnityEngine;

[CreateAssetMenu(fileName = "QuizData", menuName = "Scriptable Objects/QuizData")]
public class QuizData : ScriptableObject
{
    public Question[] questions;
}

[Serializable]
public class Question
{
    [Header("Quiz ID")]
    public int quizID;

    [Header("Options")]
    public string correctAnswer;
    public string[] wrongAnswer;
}
