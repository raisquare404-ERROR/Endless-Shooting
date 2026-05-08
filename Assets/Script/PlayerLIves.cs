using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerLIves : MonoBehaviour
{
    public int lives = 3; //total lives player has
    public TextMeshProUGUI livesText;
     public GameManager gameManager;
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateLivesUI();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void LoseLife()
    {
        lives--;
        UpdateLivesUI();
     //   Debug.Log("Lives Left:" + lives);

        if(lives <=0)
        {

            gameManager.GameOver();

     
        }
    }
    void UpdateLivesUI()
    {
        livesText.text = "lives:" + lives;
    }
  
   

    
}
