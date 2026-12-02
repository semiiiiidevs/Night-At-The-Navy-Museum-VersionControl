using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MinigameData", menuName = "Scriptable Objects/MinigameData")]
public class MinigameData : ScriptableObject
{
    public Minigame[] minigames;
}

[Serializable]
public class Minigame
{
    [Header("Minigame ID")]
    public int gameID;

    [Header("Assets")]

    public MinigameItem[] items;
}

[Serializable]
public class MinigameItem
{
    public GameObject itemPrefab;
    public Sprite spriteNormal;
    public Sprite spriteAltered;
    public Vector2 position;
}
