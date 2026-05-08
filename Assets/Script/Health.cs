using UnityEngine;


public class Health : MonoBehaviour
{
    public int health = 5; // Health of the player

    public GameObject deathEffects;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
       // Debug.Log(gameObject.name + "Health:" + health);

        if(health<=0)
        {
            Die();
        }
    }
    void Die()
    {
        if(gameObject.CompareTag("Player"))
        {
            Debug.Log("Player has died");
        }
        else if(gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Enemy has died");
        }
         Destroy(gameObject);
        Instantiate(deathEffects,transform.position,Quaternion.identity);

    }
      
    
    
}
