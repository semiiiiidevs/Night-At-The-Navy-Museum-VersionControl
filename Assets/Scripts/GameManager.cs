using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("GameManger Instance")]
    public static GameManager Instance { get; private set; }

    [Header("Data")]
    public ObjectData objectData;
    public MinigameData minigameData;

    [Header("Static Values")]
    private int[] levelsAreaCount = { 4, 3, 3 };
    public int[] scoreRewards = { 100, 75, 50, 25 };

    [Header("Game Values")]
    public int currentLevel;
    public int currentLevelRoom;
    public int currentRoomCount;
    public int tutorialArea;
    public int npcArea;
    public int minigameArea;

    public bool notebookOpened;

    public int score;

    public List<bool> hasEnteredRoom;
    public bool currentLevelClear;
    public bool tutorialClear;
    public bool npcClear;
    public bool minigameClear;

    [Header("Game Settings")]
    public int gameVolume;

    public enum LevelState
    {
        Playing,
        Paused,
        Finished
    }

    public LevelState currentState;
    public static event Action<LevelState> OnLevelStateChanged;

    public List<int> collectedObjectIDList = new();
    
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

    private void Start()
    {
        objectData = Resources.Load<ObjectData>("ObjectData");
        minigameData = Resources.Load<MinigameData>("MinigameData");


        currentLevelClear = false;
        npcClear = false;

        SetLevelState(LevelState.Playing);
        SetLevel(1);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Loaded scene: " + scene.name);

        if (scene.name == "Level 1")
        {
            SetLevel(1);
        }
        else if (scene.name == "Level 2")
        {
            SetLevel(2);
        }
        else if (scene.name == "Level 3")
        {
            SetLevel(3);
        }
    }

    public void SetLevel(int level)
    {
        currentLevel = level;
        currentRoomCount = levelsAreaCount[level - 1];
        currentLevelRoom = 1;

        foreach(ObjectItem item in objectData.objects)
        {
            Vector2Int location = item.objectLocation;

            if (location.x != level)
            {
                return;
            }
            else
            {
                if (item.objectDescription == "NPC")
                {
                    npcArea = location.y;
                }
                else if (item.objectDescription == "Minigame")
                {
                    minigameArea = location.y;
                }
            }
        }

        hasEnteredRoom.Clear();

        for (int i = 0; i < currentRoomCount; i++) 
        {
            hasEnteredRoom.Add(false);
        }

        if (level == 1)
        {
            notebookOpened = false;
            tutorialClear = false;
            tutorialArea = 1;
        }
        else
        {
            notebookOpened = true;
            tutorialClear = true;
            tutorialArea = 0;
        }
    }

    public void Pause()
    {
        SetLevelState(LevelState.Paused);
    }

    public void Resume()
    {
        SetLevelState(LevelState.Playing);
    }

    public void EndLevel()
    {
        SetLevelState(LevelState.Finished);
    }

    public void MoveLeft()
    {
        if (currentLevelRoom <= 1)
        {
            currentLevelRoom = 1;
        }
        else
        {
            currentLevelRoom--;
        }
    }
    public void MoveRight()
    {
        if (currentLevelRoom >= currentRoomCount)
        {
            if (!npcClear)
            {
                currentLevelRoom = currentRoomCount;
            }
        }
        else
        {
            currentLevelRoom++;
        }
    }

    public bool CheckForInteraction(int room)
    {
        bool roomCheck = hasEnteredRoom[room - 1];

        if (!roomCheck)
        {
            Debug.Log($"Player enters Room {room}");
            hasEnteredRoom[room - 1] = true;

            return true;
        }
        else
        {
            return false;
        }
    }

    public void SetLevelState(LevelState state)
    {
        if (currentState == state) return;

        currentState = state;
        OnLevelStateChanged?.Invoke(state);
    }
}
