using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;

    // Start is called before the first frame update
    void Start()
    {
        Instantiate(enemyPrefab, GetSpawnPosition(), enemyPrefab.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Vector3 GetSpawnPosition()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(-9f, 9f), 0.0f, Random.Range(-9.0f, 9.0f));
        return spawnPosition;
    }
}
