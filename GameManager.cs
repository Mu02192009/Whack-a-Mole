using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] TMP_Text scoreText;
    public TMP_Text timerText;

    public float timeLimit = 30f;
    public float speedMultiplier = 1f;
    int score = 0;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int value)
    {
        score += value;

        Debug.Log("Score = " + score);

        scoreText.text = "Score : " + score;
    }
    void Update()
    {
        timeLimit -= Time.deltaTime;

        timerText.text =
            "Time : " + Mathf.Ceil(timeLimit);

        speedMultiplier = 1f + (30f - timeLimit) * 0.05f;

        if (timeLimit <= 0)
        {
            timerText.text = "Time Up!";
            Time.timeScale = 0;
        }
    }
}