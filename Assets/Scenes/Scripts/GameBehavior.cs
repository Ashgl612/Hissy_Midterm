using UnityEngine;
using TMPro;

public class GameBehavior: MonoBehaviour
{
    public static GameBehavior Instance;

    private Utilities.GameState _gameState;
    public Utilities.GameState GameState
    {
        get => _gameState;
        set
        {
           _gameState = value;

              if (_pauseText != null)
                {
                    _pauseText.gameObject.SetActive(_gameState == Utilities.GameState.Pause);
                }

                if (_gameOverText != null)
                {
                    _gameOverText.gameObject.SetActive(_gameState == Utilities.GameState.GameOver);
                }

                Time.timeScale = (_gameState == Utilities.GameState.Play) ? 1f : 0f;
        }
    }

    [SerializeField] private TMP_Text _pauseText;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _gameOverText;

    private int _score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        _score = 0;
        UpdateScoreUI();
        GameState = Utilities.GameState.Play;
    }

    private void Update()
    {
        if (GameState == Utilities.GameState.Play || GameState == Utilities.GameState.Pause)
            {
                if (Input.GetKeyDown(KeyCode.P))
                {
                    GameState = GameState == Utilities.GameState.Play
                        ? Utilities.GameState.Pause
                        : Utilities.GameState.Play;
                }
            }

       if (GameState == Utilities.GameState.GameOver)
            {
                if (Input.GetKeyDown(KeyCode.Return))
                {
                    ResetGame();
                     GameState = Utilities.GameState.Play;
                    
                }
            }
    }

    private void ResetGame()
    {
        ResetScore();

        Snake snake = FindObjectOfType<Snake>();
        if (snake != null)
        {
            snake.ResetState();
        }
    }

    public void AddScore(int amount)
    {
        _score += amount;
        UpdateScoreUI();
    }

    public void ResetScore()
    {
        _score = 0;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (_scoreText != null)
        {
            _scoreText.text = "Score: " + _score;
        }
    }

    public void GameOver()
    {
        GameState = Utilities.GameState.GameOver;
    }
}
