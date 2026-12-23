using System;
using UnityEngine;

public enum OverworldObjectType
{
    Item,
    NPC,
    Minigame
}

[CreateAssetMenu(fileName = "ObjectData", menuName = "Scriptable Objects/ObjectData")]
public class ObjectData : ScriptableObject
{
    public ObjectItem[] objects;

    public GameObject playerPrefab;
    public PlayerPosition[] playerPos;
}

[Serializable]
public class ObjectItem
{
    public OverworldObjectType objectType;

    [Header("Prefab")]
    public GameObject objectPrefab;

    //Sprites
    public Sprite overworldSprite;
    public Sprite iconSprite;

    [Header("Properties")]
    public int objectID;
    public string objectName;       
    [TextArea(2, 4)]
    public string objectDescription;

    public Vector2Int objectLocation;
    public Vector3 objectCoordinates;
}

[Serializable]
public class PlayerPosition
{
    public bool isFlipped;
    public Vector2Int playerLocation;
    public Vector3 playerCoordinates;
}
