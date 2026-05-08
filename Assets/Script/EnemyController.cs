using UnityEngine;
using UnityEngine.Audio;


public class EnemyController : MonoBehaviour
{
    private Rigidbody enemyRb;

    public float speed = 5f; // Speed of the enemy movement
    public int health = 3; // Health of the enemy
    public GameObject enemyfirePrefabs; // Prefab for the enemy's projectile

    public int scoreValue = 10; // Score value awarded to the player when this enemy is destroyed

    public GameObject GameManager;

    AudioSource audioSource;
    private PlayerLIves playerLives;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        InvokeRepeating("Shoot", 1f, 5f); // Call the Shoot method every 2 seconds after a delay of 1 second
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward*  speed * Time.deltaTime);
        
    }
    private void OnDestroy()
    {
        //  GameManager.AddScore(scoreValue);
        
    }
    void Shoot()
    {
        Instantiate(enemyfirePrefabs, transform.position, enemyfirePrefabs.transform.rotation);
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
           // Debug.Log("Enemy bullet has collided with player");
          //  Destroy(other.gameObject); // Destroy the player
            audioSource.Play();
            Destroy(gameObject); // Destroy the enemy bullet
           
        }
       
    }
      
    
 }



