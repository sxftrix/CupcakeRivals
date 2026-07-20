using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI player1ScoreText;
    public TextMeshProUGUI player2ScoreText;
    public TextMeshProUGUI timerText;
    public GameObject winPanel;
    public TextMeshProUGUI winText;

    public GameObject startPanel;

    private int player1Score = 0;
    private int player2Score = 0;

    public float matchTime = 60f;
    private bool gameEnded = false;
    private bool gameStarted = false;

    public bool HasGameStarted => gameStarted;

    public Renderer player1Renderer;
    public Renderer player2Renderer;

    public Material catNormal;
    public Material catGlowing;
    public Material dogNormal;
    public Material dogGlowing;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogWarning("Multiple GameManagers found in scene! Destroying duplicate.");
            Destroy(gameObject);
            return;
        }

        instance = this;

        if (player1ScoreText == null) Debug.LogError("GameManager: Player1ScoreText not assigned!");
        if (player2ScoreText == null) Debug.LogError("GameManager: Player2ScoreText not assigned!");
        if (timerText == null) Debug.LogError("GameManager: TimerText not assigned!");
        if (winPanel == null) Debug.LogError("GameManager: WinPanel not assigned!");
        if (winText == null) Debug.LogError("GameManager: WinText not assigned!");

        if (winPanel != null)
            winPanel.SetActive(false);

        if (startPanel != null)
            startPanel.SetActive(true);
    }

    void Start()
    {
        UpdateLeaderGlow();
    }

    public void StartGame()
    {
        if (gameStarted) return;

        gameStarted = true;

        if (startPanel != null)
            startPanel.SetActive(false);

        Debug.Log("Game started!");
    }

    void Update()
    {
        if (!gameStarted || gameEnded) return;

        matchTime -= Time.deltaTime;
        if (matchTime <= 0)
        {
            matchTime = 0;
            EndGame();
        }

        if (timerText != null)
            timerText.text = Mathf.CeilToInt(matchTime).ToString();
    }

    public void AddScore(bool isPlayerOne, int points)
    {
        if (!gameStarted || gameEnded) return;

        if (isPlayerOne)
        {
            player1Score += points;
            if (player1ScoreText != null)
                player1ScoreText.text = "Score: " + player1Score;
        }
        else
        {
            player2Score += points;
            if (player2ScoreText != null)
                player2ScoreText.text = "Score: " + player2Score;
        }

        Debug.Log($"Score updated -> P1: {player1Score}, P2: {player2Score}");
        UpdateLeaderGlow();
    }

    void UpdateLeaderGlow()
    {
        bool p1Leads = player1Score > player2Score;
        bool p2Leads = player2Score > player1Score;

        if (player1Renderer != null && catNormal != null && catGlowing != null)
        {
            player1Renderer.material = p1Leads ? catGlowing : catNormal;
        }

        if (player2Renderer != null && dogNormal != null && dogGlowing != null)
        {
            player2Renderer.material = p2Leads ? dogGlowing : dogNormal;
        }
    }

    void EndGame()
    {
        gameEnded = true;

        if (winPanel != null)
            winPanel.SetActive(true);

        if (winText == null) return;

        if (player1Score > player2Score)
            winText.text = "Player 1 Wins!";
        else if (player2Score > player1Score)
            winText.text = "Player 2 Wins!";
        else
            winText.text = "It's a Tie!";
    }
}