using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    private int score = 0;
    private EnemyFollow _enemy;

    void Start()
    {
        _enemy = FindFirstObjectByType<EnemyFollow>();
        UpdateScoreDisplay();
    }

    public void AddCoin()
    {
        score++;
        UpdateScoreDisplay();

        if (_enemy != null)
        {
            _enemy.IncreaseSpeed();
        }

        Debug.Log("Score: " + score);
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}