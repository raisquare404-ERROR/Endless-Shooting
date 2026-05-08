using UnityEngine;
using UnityEngine.Audio;

public class EnemyShooting : MonoBehaviour
{
    private Rigidbody enemyFireRb;
    public GameObject enemyfirePrefabs;
    public float speed=5f;
    public float fireBallDamage = 10f; // Damage dealt by the enemy fireball
   

    AudioSource audioSource;
    public GameObject hitEffects;// partical prefabs


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyFireRb=GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    
}

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime ,Space.World);

        
    }
   
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
           Health health = other.gameObject.GetComponent<Health>();

            if (health != null)
            {
                //Debug.Log("Enemy bullet has collided with player and is dealing damage");
                health.TakeDamage(2); // Apply damage to the player
            }
            PlayerLIves playerLives = other.GetComponent<PlayerLIves>();
          //  Debug.Log("Enemy bullet has collided with player");
           // Debug.Log("PlayerLives is reduced");
            
            Destroy(gameObject); // Destroy the enemy bullet

            PlayerLIves playerlives = other.GetComponent<PlayerLIves>();

            if(playerLives != null)
            {
                playerLives.LoseLife(); 
               
            }
            if(other.CompareTag("Player"))
            {
              //  audioSource.Play();
               Instantiate(hitEffects,transform.position, Quaternion.identity);
            }
          
        }
      
        if (other.gameObject.CompareTag("FireBall"))
        {
            //Debug.Log("Fireball has collieded with enemyFireBall");
            Destroy(gameObject);
        }
       

    }
}
