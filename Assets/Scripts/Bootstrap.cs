using UnityEngine;
using UnityEngine.UI;

public class Bootstrap : MonoBehaviour
{
    public ScoreManager ScoreManager { get; private set; }
    public string Username = "Player";
    public int XP;

    [SerializeField] private Text _counterText;

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(Username))
            Username = "Player";

        ScoreManager = new ScoreManager();

        var spawner = FindObjectOfType<Spawner>();
        if (spawner != null)
            spawner.ScoreManager = ScoreManager;
    }

    private void Start()
    {
        if (_counterText == null)
        {
            _counterText = GameObject.Find("CurrentScore")?.GetComponent<Text>();
            if (_counterText == null)
                Debug.LogError("Bootstrap: Could not find 'CurrentScore' Text");
        }
    }

    private void Update()
    {
        XP = ScoreManager.CurrentScore;
        if (_counterText != null)
            _counterText.text = XP.ToString();
    }
}
