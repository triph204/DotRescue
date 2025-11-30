using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lastScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("Count Up Settings")]
    [SerializeField] private float countSpeed = 500f; // số điểm tăng mỗi giây

    private void Start()
    {
        int lastScore = GameManager.Instance != null ? GameManager.Instance.GetLastScore() : 0;
        int highScore = PlayerPrefs.GetInt("HighScore", 0); // HighScore hiện tại trong PlayerPrefs
        int oldHighScore = highScore;

        // Hiển thị LastScore luôn chạy count-up
        StartCoroutine(CountUpScore(lastScoreText, lastScore));

        // Chỉ chạy count-up HighScore khi LastScore > HighScore cũ
        if (lastScore > oldHighScore)
        {
            StartCoroutine(CountUpScore(highScoreText, lastScore));
        }
        else
        {
            highScoreText.text = highScore.ToString();
        }
    }

    private IEnumerator CountUpScore(TextMeshProUGUI text, int targetScore)
    {
        int displayedScore = 0;
        float increment = countSpeed * Time.deltaTime;

        while (displayedScore < targetScore)
        {
            displayedScore += Mathf.CeilToInt(increment);
            if (displayedScore > targetScore)
                displayedScore = targetScore;

            text.text = displayedScore.ToString();
            yield return null;
        }
    }
    public void SwitchScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
