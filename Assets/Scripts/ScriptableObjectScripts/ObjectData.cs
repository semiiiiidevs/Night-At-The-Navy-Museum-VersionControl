using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ObjectData", menuName = "Scriptable Objects/ObjectData")]
public class ObjectData : ScriptableObject
{
    public ObjectItem[] objects;
}

[Serializable]
public class ObjectItem
{
    [Header("Prefab")]
    public GameObject objectPrefab;

    [Header("Properties")]
    public int objectID;
    public string objectName;
    public string objectDescription;

    public Vector2Int objectLocation;
    public Vector3 objectCoordinates;
}
