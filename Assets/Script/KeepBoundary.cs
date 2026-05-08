using UnityEngine;

public class KeepBoundary : MonoBehaviour
{
    private float topBound = 25f;
    private float lowerBound = -15f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.z>topBound)
        {
            Destroy(gameObject);
        }
        if (transform.position.z < lowerBound)
        {
            Destroy(gameObject);
        }/* else if (transform.position.z > lowerBound)
        {
            Debug.Log("Game Over");
            Destroy(gameObject);
        }*/
    }
}
