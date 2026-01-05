using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerTile : MonoBehaviour
{
   
    void Update()
    {
        
    }

    public GameObject enemyToSpawn; // Drag enemy prefab here
    public Transform spawnPoint;    // custom spawn location
    public float spawnDelay = 1f;   // Delay in seconds
    public float resetCooldown = 2f;

    private bool isSpawning = false;
    //private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSpawning) return;

        if (other.CompareTag("Player"))
        {
            isSpawning = true;
            //Debug.Log("player touched the skull!!");

            Invoke(nameof(SpawnEnemy), spawnDelay);
        }
    }

    void SpawnEnemy()
    {
        Debug.Log("enemy is spawned");
        SFXManager.Instance.PlaySFX(SFXManager.Instance.damage);

        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Instantiate(enemyToSpawn, pos, Quaternion.identity);
        Invoke(nameof(ResetSpawner), resetCooldown);
    }

    void ResetSpawner()
    {
        isSpawning = false;
    }
}
