using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public List<GameObject> targets;
    private float spawnRate = 1.0f;
    private int score = 0;
    public int startingLives = 10;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI livesText;
    public bool isGameActive;
    public Button restartButton;
    public GameObject titleScreen;
    public GameObject gameScreen;
    public GameObject gameOverScreen;

    public int CurrentLives { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        titleScreen.SetActive(true);
        gameScreen.SetActive(false);
        gameOverScreen.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartGame()
    {
        titleScreen.SetActive(false);
        gameScreen.SetActive(true);
        gameOverScreen.SetActive(false);

        isGameActive = true;
        StartCoroutine(SpawnTarget());
        UpdateScore(0);
        CurrentLives = startingLives;
        livesText.text = "Lives: " + startingLives;



    }

    IEnumerator SpawnTarget()
    {

        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targets.Count);
            Instantiate(targets[index]);
        }
    }

    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    public void UpdateLives()
    {
        CurrentLives -= 1;
        livesText.text = "Lives: " + CurrentLives;
        if (CurrentLives == 0) { GameOver(); }
    }

    public void GameOver()
    {
        isGameActive = false;
        gameScreen.SetActive(false);
        gameOverScreen.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
