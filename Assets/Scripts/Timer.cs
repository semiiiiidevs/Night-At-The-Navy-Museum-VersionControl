using UnityEngine;
using System.Collections;
using TMPro;

public class Timer : MonoBehaviour
{
    [Header("Text Display")]
    public TMP_Text timerText;

    [Header("Timer Values")]
    [HideInInspector] public int timeInSeconds = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timerText = GetComponent<TMP_Text>();
        UpdateTimerDisplay();
        StartCoroutine(RunTimer());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void UpdateTimerDisplay()
    {
        int minutes = (int)Mathf.Floor(timeInSeconds / 60);
        int seconds = timeInSeconds % 60;
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private IEnumerator RunTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            timeInSeconds++;
            UpdateTimerDisplay();
        }
    }
}
