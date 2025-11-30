using UnityEngine;
using TMPro;

public class SetupGameU : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreUI;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetScoreText(scoreUI);
            GameManager.Instance.ResetScore();  // reset điểm khi chơi lại
        }
    }
}
