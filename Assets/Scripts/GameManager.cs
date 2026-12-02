using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("GameManger Instance")]
    public static GameManager Instance { get; private set; }

    [Header("Static Values")]
    public int[] scoreRewards = { 100, 75, 50, 25 };

    [Header("Game Values")]
    public int currentLevel;
    public int currentLevelArea;
    public int currentLevelAreaCount;
    public int score; 
    public bool currentLevelClear;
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

    private int[] levelsAreaCount = new int[] { 4, 3, 3 };
    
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
        currentLevelClear = false;
        npcClear = false;

        SetLevelState(LevelState.Playing);
        SetLevel(1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetLevel(int level)
    {
        currentLevel = level;
        currentLevelAreaCount = levelsAreaCount[level - 1];
        currentLevelArea = 1;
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
        if (currentLevelArea <= 1)
        {
            currentLevelArea = 1;
        }
        else
        {
            currentLevelArea--;
        }
    }
    public void MoveRight()
    {
        if (currentLevelArea >= currentLevelAreaCount)
        {
            if (!npcClear)
            {
                currentLevelArea = currentLevelAreaCount;
            }
            else
            {
                EndLevel();
            }
        }
        else
        {
            currentLevelArea++;
        }
    }

    public void SetLevelState(LevelState state)
    {
        if (currentState == state) return;

        currentState = state;
        OnLevelStateChanged?.Invoke(state);
    }
}
