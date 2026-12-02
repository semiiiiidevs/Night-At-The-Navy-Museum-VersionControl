using UnityEngine;
using TMPro;

public class LevelEndStatsDisplay : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text scoreValueDisplay;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        scoreValueDisplay.text = GameManager.Instance.score.ToString();
    }
}
