using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemiesPrefabs;
    
   // public GameObject[] rocksPrefabs;
    
    public float startDelay = 0.5f;
    private float spawnPosY = 1f;
    private float spawnRangeX = 15f;
    private float spawnPosZ = 25f;

    public GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      //  SpawnEnemy();
       // SpawnRock();
        StartCoroutine(SpawnEnemyRoutine());
       // StartCoroutine(SpawnRockRoutine());
    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator SpawnEnemyRoutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(1);
            SpawnEnemy();
            
        }
    }
/*   IEnumerator SpawnRockRoutine()
    {
        while (gameManager.isGameActive)
        {
            yield return new WaitForSeconds(3);
            SpawnRock();

        }
    }*/

    void SpawnEnemy()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnPosY, spawnPosZ);
        int enemyIndex = Random.Range(0, enemiesPrefabs.Length);
        Instantiate(enemiesPrefabs[enemyIndex], spawnPos, enemiesPrefabs[enemyIndex].transform.rotation);
    }
  /*  void SpawnRock()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), spawnPosY, spawnPosZ);
        int rockIndex = Random.Range(0, rocksPrefabs.Length);
        Instantiate(rocksPrefabs[rockIndex], spawnPos, rocksPrefabs[rockIndex].transform.rotation);
    }*/
}
