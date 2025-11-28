using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int score = 0;
    public float timeLimit = 30f;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI finalScoreText;
    public GameObject retryButton;
    public GameObject titleButton;
    private bool isGameOver = false;
    
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScoreUI();
        scoreText.gameObject.SetActive(true);
        finalScoreText.gameObject.SetActive(false);

        if (retryButton != null)
            retryButton.SetActive(false);
        if (titleButton != null)
            titleButton.SetActive(false);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void Update()
    {
        if (isGameOver) return;

        timeLimit -= Time.deltaTime;

        timeText.text = "Time: " + Mathf.Ceil(timeLimit).ToString();

        if (timeLimit <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        FruitSpawner spawner = FindAnyObjectByType<FruitSpawner>();
        if (spawner != null)
            spawner.canSpawn = false;

        BasketController basket = FindAnyObjectByType<BasketController>();
        if (basket != null)
            basket.enabled = false;

        finalScoreText.text = "Score: " + score.ToString();
        finalScoreText.gameObject.SetActive(true);
        scoreText.gameObject.SetActive(false);

        if (retryButton != null)
            retryButton.SetActive(true);
        if (titleButton != null)
            titleButton.SetActive(true);
    }

    public void Retry()
    {
        StartCoroutine(RetryAfterDelay());
    }

    private IEnumerator RetryAfterDelay()
    {
        Time.timeScale = 1f;
        yield return new WaitForSeconds(0.15f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScene");
    }
}
