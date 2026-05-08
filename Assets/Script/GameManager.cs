using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public int score = 0; //store score
    public TextMeshProUGUI scoreText; //ui text refernce
    public int highScore;
    public TextMeshProUGUI highScoreText; //store the high score 
 
    public bool isGameActive;
    public GameObject gameOverPanel;
    public GameObject playButton;
    public GameObject restartButton;
    public GameObject quitButton;
    public GameObject gameOverText;
    public GameObject playAgainButton;

    private PlayerLIves playerLives;
    public TextMeshProUGUI gameTitleText;
  //  public TextMeshProUGUI titlegameOverText;
    public GameObject deathEffects;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       

        Time.timeScale = 0f; //pause at start

        gameOverPanel.SetActive(true); //show the play button at start
        playButton.SetActive(true);
        restartButton.SetActive(false);
        quitButton.SetActive(false);
        gameOverText.SetActive(false);
        playAgainButton.SetActive(false);
        gameTitleText.gameObject.SetActive(true);
        if (playerLives != null)

        {
            Instantiate(deathEffects, transform.position, Quaternion.identity);
            GameOver();

        }

        UpdateScoreUI();
        // Load and Save high Score 
        highScore = PlayerPrefs.GetInt("HighScore",0);

        highScoreText.text = "high Score:" + highScore;
      
            isGameActive = true;
       
    }

    // Update is called once per frame
    void Update()
    {
        
       
    }
 
    public void PlayGame()
    {
        Time.timeScale = 1f; //hide the panel when the game start

        gameOverPanel.SetActive(false);
        gameTitleText.gameObject.SetActive(false);

    }
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();

        //Check if new high Score
        if(score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            highScoreText.text = "High Score:" + highScore;
        //    highScoreText.text = "High Score:" + highScore;
        }
    }
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;

        //Show the Game over ui
        playButton.SetActive(false);
        restartButton.SetActive(true);
        quitButton.SetActive(true);
        gameOverText.SetActive(true);

        gameTitleText.gameObject.SetActive(false);


        // Debug.Log("GameOver");
        //Destroy(gameObject); // Destroy the player

        if (playerLives !=null) //(gameManager != null && gameManager.gameOverText != null)
        {
            score = 0;
            UpdateScoreUI();

         
            Time.timeScale = 0f;
            isGameActive = false;
        }

        //You can restart level or show game over UI
     

    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        //only show the play button

        playButton.SetActive(false);
        restartButton.SetActive(false);
        quitButton.SetActive(false);
        gameOverText.SetActive(false);
        playAgainButton.SetActive(true);

        gameOverPanel.SetActive(true);
        Application.Quit();
        Debug.Log("Quit Game");
    }
    public void PlayAgain()
    {
      
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
   
    void UpdateScoreUI()
    {
        scoreText.text = "Score:" + score;
    }
}
