using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


public class PlayerController : MonoBehaviour
{
    public float speed = 5f; //Speed of player movement
    private Rigidbody playerRb;

    public float xRange = 15f; //Range of player movement in the x-axis
    public float zRange = 10f; //Range of player movement in the z-axis
    public float horizontalInput; //store horizonal input from the player
    public float verticalInput;   //store vertical input from the player
    public int health = 5; //Health of the player

    public GameObject projectilePrefabs; //store the fireball  projectile prefabs
    public GameManager gamemanager;
    public GameObject deathEffects;
    AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
      
        audioSource= GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        //keep the player in bounds x-axis 
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        // keep the player in bounds z-axis
        if (transform.position.z < -zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -zRange);
        }
        if (transform.position.z > zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRange);
        }


        transform.Translate(Vector3.forward * verticalInput * speed * Time.deltaTime);
        transform.Translate(Vector3.right * horizontalInput * speed * Time.deltaTime);

        //player fire at enemy

        if (Input.GetKeyDown(KeyCode.Space))
        {

            //launch the fireball projectile from the player's position
            Instantiate(projectilePrefabs, transform.position, projectilePrefabs.transform.rotation);
          
        }

    }

    private void OnCollisionEnter(Collision other)
    {
        //if player collied with enemy "destroy player"
        if (other.gameObject.CompareTag("Enemy"))
        {
           // Debug.Log("player has collided with enemy");
            Instantiate(deathEffects, transform.position, Quaternion.identity);
            Destroy(gameObject);//player dies here
            audioSource.Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Rock"))
        {
           // Debug.Log("Player has collided with rock");
            Destroy(other.gameObject);

        }
    }
}

