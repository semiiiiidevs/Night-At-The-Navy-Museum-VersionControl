using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class NotebookInstructions : MonoBehaviour
{
    public DialogueManager dialogueManager;
    
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private GameObject[] instructions;

    [SerializeField] private GameObject exitPanel;

    private Button instructionButton;
    private bool activated;
    private int step;
    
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
        activated = !GameManager.Instance.notebookOpened;

        instructionPanel.SetActive(activated);
        exitPanel.SetActive(!activated);

        if (activated)
        {
            GameManager.Instance.notebookOpened = true;
            step = 0;
            DisplayInstruction();
        }
    }

    private void OnDisable()
    {
        if (activated)
        {
            GameManager.Instance.notebookOpened = true;
            dialogueManager.StartDialogueItem(0);
        }
    }

    private void DisplayInstruction()
    {
        GameObject target = instructions[step];

        if (target == null) 
        {
            Debug.LogError("Missing step");
            return;
        }

        foreach(GameObject item in instructions)
        {
            if (item == target)
            {
                item.SetActive(true);
            }
            else
            {
                item.SetActive(false);
            }
        }
    }

    public void NextInstruction()
    {
        if (step + 1 == instructions.Length)
        {
            instructionPanel.SetActive(false);
            exitPanel.SetActive(true);
        }
        else
        {
            step++;
            DisplayInstruction();
        }
    }
}
