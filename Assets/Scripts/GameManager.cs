using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameplay Settings")]
    public float pointsPerSecond = 1f;

    private TextMeshProUGUI scoreText;

    private float currentScore = 0f;
    private bool isGameOver = false;
    private int lastScore = 0;

    private float timer = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (isGameOver) return;

        // cộng điểm theo thời gian
        currentScore += pointsPerSecond * Time.deltaTime;

        // hiển thị điểm
        if (scoreText != null)
            scoreText.text = Mathf.FloorToInt(currentScore).ToString();
    }

    // GÁN LẠI UI KHI LOAD SCENE PLAY
    public void SetScoreText(TextMeshProUGUI txt)
    {
        scoreText = txt;
    }

    public int GetScore() => Mathf.FloorToInt(currentScore);

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        lastScore = Mathf.FloorToInt(currentScore);

        // lưu high score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (lastScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", lastScore);
            PlayerPrefs.Save();
        }

        // load menu sau delay
        StartCoroutine(LoadMenuAfterDelay(1.5f));
    }

    IEnumerator LoadMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("Menu");
    }

    public int GetLastScore() => lastScore;
    public int GetHighScore() => PlayerPrefs.GetInt("HighScore", 0);

    public void ResetScore()
    {
        currentScore = 0f;
        isGameOver = false;
        timer = 0f;
    }
}
