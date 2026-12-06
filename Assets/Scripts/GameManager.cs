using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ZombieSpawner zombieSpawner;
    [SerializeField] private HighscoreManager highscoreManager;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private GameObject loseMenu;
    [SerializeField] private TextMeshProUGUI zombiesEliminatedText;
    [SerializeField] private TextMeshProUGUI yourTimeText;
    [SerializeField] private TextMeshProUGUI bestTimeText;
    [SerializeField] private GameObject highscoreMenu;

    public bool gameStarted = false;
    public bool gameOver = false;
    public bool gameWon = false;

    public bool easyMode = true;

    public float timer = 0f;

    public GameObject startMenu;

    private void Start()
    {
        Debug.Log("Game resolution: " + Screen.width + " x " + Screen.height);
    }

    private void Update()
    {
        if (gameStarted && !gameOver && !gameWon)
        {
            timer += Time.deltaTime;
        }
    }

    public void StartEasy()
    {
        easyMode = true;
        timer = 0f;
        gameStarted = true;
        gameOver = false;
        gameWon = false;

        zombieSpawner.setDifficulty();

        startMenu.SetActive(false);

    }

    public void StartNormal()
    {
        easyMode = false;
        timer = 0f;
        gameStarted = true;
        gameOver = false;
        gameWon = false;

        zombieSpawner.setDifficulty();

        startMenu.SetActive(false);
    }

    public void WinGame()
    {
        if (gameWon || gameOver)
        {
            return;
        }

        gameWon = true;
        gameStarted = false;

        highscoreManager.SaveHighscore(timer, easyMode);

        int minutes = (int)(timer / 60);
        int seconds = (int)(timer % 60);

        yourTimeText.text = "YOUR TIME: " +
        minutes.ToString("00") + ":" +
        seconds.ToString("00");

        float bestTime = highscoreManager.GetBestTime(easyMode);

        int bestMinutes = (int)(bestTime / 60);
        int bestSeconds = (int)(bestTime % 60);

        bestTimeText.text = "BEST TIME: " +
        bestMinutes.ToString("00") + ":" +
        bestSeconds.ToString("00");

        winMenu.SetActive(true);

        Debug.Log("Je hebt gewonnen! Tijd: " + timer);
    }

    public void LoseGame()
    {
        if (gameWon || gameOver)
        {
            return;
        }

        gameOver = true;
        gameStarted = false;

        zombiesEliminatedText.text =
        "ZOMBIES ELIMINATED: " + zombieSpawner.KilledZombies + "/30";

        loseMenu.SetActive(true);

        Debug.Log("Game over! Tijd: " + timer);
    }

    public void OpenHighscores()
    {
        startMenu.SetActive(false);
        highscoreMenu.SetActive(true);
        highscoreManager.ShowHighscores();
    }
    public void CloseHighScores()
    {
        highscoreMenu.SetActive(false);
        startMenu.SetActive(true);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
