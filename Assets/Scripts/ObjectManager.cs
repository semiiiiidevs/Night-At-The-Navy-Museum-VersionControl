using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    [Header("Object Manager Instance")]
    public static ObjectManager Instance { get; private set; }

    public ObjectData objectData;

    private List<GameObject> spawnedInstances = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectData = Resources.Load<ObjectData>("ObjectData");

        if (objectData != null) 
        {
            Debug.Log("Object data loaded successfully");
        }
        else
        {
            Debug.LogError("Asset not found at specified path");
        }

        RefreshObjects();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DestroyAllObjects()
    {
        foreach (GameObject instance in spawnedInstances)
        {
            if (instance != null)
            {
                Destroy(instance);
            }
        }

        spawnedInstances.Clear();
    }

    public void RefreshObjects()
    {
        int level = GameManager.Instance.currentLevel;
        int area = GameManager.Instance.currentLevelRoom;
        //List<int> currentObjectsCollected = GameManager.Instance.collectedObjectIDList;

        Vector2Int playerPos = new Vector2Int(level, area);

        DestroyAllObjects();

        foreach (ObjectItem item in objectData.objects)
        {
            if (item.objectLocation == playerPos)
            {
                GameObject itemSpawned = Instantiate(item.objectPrefab, item.objectCoordinates, Quaternion.identity);
                ObjectInformation itemSpawnedInformation = itemSpawned.GetComponent<ObjectInformation>();
                SpriteRenderer sr = itemSpawned.GetComponent<SpriteRenderer>();

                sr.sortingOrder = -1;
                sr.sprite = item.overworldSprite;

                spawnedInstances.Add(itemSpawned);

                itemSpawnedInformation.ItemID = item.objectID;
                itemSpawnedInformation.ItemName = item.objectName;
                itemSpawnedInformation.ItemDescription = item.objectDescription;
            }
        }

        foreach (PlayerPosition target in objectData.playerPos)
        {
            if(target.playerLocation == playerPos)
            {
                GameObject playerPrefab = Instantiate(objectData.playerPrefab, target.playerCoordinates, Quaternion.identity);

                SpriteRenderer sr = playerPrefab.GetComponent<SpriteRenderer>();

                sr.flipX = target.isFlipped;

                spawnedInstances.Add(playerPrefab);
            }
        }
    }
}
