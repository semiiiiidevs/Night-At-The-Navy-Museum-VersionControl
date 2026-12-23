using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    public static BackgroundManager Instance { get; private set; }

    [SerializeField] private Sprite[] levelOneBGS = new Sprite[3];
    [SerializeField] private Sprite[] levelTwoBGS = new Sprite[3];
    [SerializeField] private Sprite[] levelThreeBGS = new Sprite[3];

    [SerializeField] private Sprite[][] BGSArray;

    private SpriteRenderer sr;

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

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        BGSArray = new Sprite[][] { levelOneBGS, levelTwoBGS, levelThreeBGS };
        CallBackground();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CallBackground()
    {
        Sprite currentSprite = BGSArray[GameManager.Instance.currentLevel - 1][GameManager.Instance.currentLevelRoom - 1];

        sr.sprite = currentSprite;
    }
}
