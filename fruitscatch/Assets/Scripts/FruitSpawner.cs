using UnityEngine;
using System.Collections;

public class FruitSpawner : MonoBehaviour
{
    [System.Serializable]
    public class FruitSetting
    {
        public GameObject prefab;
        public float spawnInterval = 1f;
        public float gravityScale = 1f;
    }
    
    public FruitSetting[] fruits;
    public float spawnRangeX = 7.5f;
    public float initialDelay = 1.0f;
    public bool canSpawn = true;
    
    void Start()
    {
        foreach (var fruit in fruits)
        {
            if (fruit.prefab != null)
                StartCoroutine(SpawnRoutine(fruit));
        }
    }

    IEnumerator SpawnRoutine(FruitSetting fruit)
    {
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            if (!canSpawn) yield break;
            
            float xPos = Random.Range(-spawnRangeX, spawnRangeX);
            Vector2 spawnPos = new Vector2(xPos, transform.position.y);

            GameObject obj = Instantiate(fruit.prefab, spawnPos, Quaternion.identity);
        
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.gravityScale = fruit.gravityScale;

            yield return new WaitForSeconds(fruit.spawnInterval);
        }
    }
}
