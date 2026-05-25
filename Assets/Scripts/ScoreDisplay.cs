using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highscoreText;

    // Update is called once per frame
    void Update()
    {
        scoreText.text = GameManager.Instance.Score.ToString();
        highscoreText.text = "HI: " + GameManager.Instance.Highscore.ToString();
    }
}
