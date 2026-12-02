using UnityEngine;
using UnityEngine.UI;

public class MinigameOptionContainer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button btn;
    public Image img;

    [Header("Values")]
    public bool hasBeenInteracted;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        btn = GetComponent<Button>();
        img = GetComponent<Image>();

        Color defaultColor = Color.white;

        img.color = defaultColor;

        hasBeenInteracted = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Select()
    {

        Color selectColor = Color.grey;
        img.color = selectColor;

        hasBeenInteracted = true;

        btn.onClick.RemoveAllListeners();
    }
}
