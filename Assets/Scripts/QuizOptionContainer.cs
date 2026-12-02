using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizOptionContainer : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text optionText;
    public GameObject greyFilter;
    public Button btn;

    [Header("Values")]
    public int buttonID;
    public bool hasBeenInteracted;
    public bool isCorrectOption;

    void Start()
    {
        greyFilter.SetActive(false);
        hasBeenInteracted = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Select()
    {
        greyFilter.SetActive(true);
        hasBeenInteracted = true;

        btn.onClick.RemoveAllListeners();
    }
}
