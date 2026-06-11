using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameData gameData;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private const string PrefKeyScore = "HighScore";
    private const string PrefKeyScoreName = "HighScoreName";

    private int currentScore = 0;
    private int highScore;
    private string highScoreName;

    private void Start()
    {
        highScore = PlayerPrefs.GetInt(PrefKeyScore, 0);
        highScoreName = PlayerPrefs.GetString(PrefKeyScoreName, "Nobody");
        UpdateUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            AddScore(10);

        if (Input.GetKeyDown(KeyCode.Escape))
            ReturnToMenu();
    }

    private void AddScore(int amount)
    {
        currentScore += amount;

        if (currentScore > highScore)
        {
            highScore = currentScore;
            highScoreName = gameData.playerName;
            PlayerPrefs.SetInt(PrefKeyScore, highScore);
            PlayerPrefs.SetString(PrefKeyScoreName, highScoreName);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        scoreText.text = $"{gameData.playerName}: {currentScore}";
        highScoreText.text = $"Best: {highScoreName} — {highScore}";
    }

    private void ReturnToMenu()
    {
        SceneManager.LoadScene("Menu01"); // must match your scene name
    }
}
