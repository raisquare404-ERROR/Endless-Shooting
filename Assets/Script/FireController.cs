using UnityEngine;
using UnityEngine.Audio;

public class FireController : MonoBehaviour
{
  
    public float fireSpeed = 10f; // Speed at which the fire moves

   public GameObject fireBall; // Reference to the fireball prefab

    public float fireBallDamage = 10f; // Damage dealt by the fireball

    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //  fireBall=GameObject.Find("FireBall");
        audioSource = GetComponent<AudioSource>();
    }


    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * fireSpeed * Time.deltaTime,Space.World); // Move the fire forward at a constant speed

    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy"))
        {
            Health health = other.GetComponent<Health>();

            if(health !=null)
            {
               // Debug.Log("Fireball has collided with enemy and is dealing damage");
                health.TakeDamage(2);
            }
             //Debug.Log("Fireball has collided with enemy");

            Destroy(other.gameObject); // Destroy the enemy
            
            Destroy(gameObject); // Destroy the fireball
            Object.FindFirstObjectByType<GameManager>().AddScore(10);
            if (other.CompareTag("Enemy"))
            {
                if (audioSource != null)
                {
                    if (!audioSource.enabled)
                        audioSource.enabled = true;

                    if (!gameObject.activeInHierarchy)
                        gameObject.SetActive(true);

                    audioSource.Play();
                }
            }

        }

    }

}
