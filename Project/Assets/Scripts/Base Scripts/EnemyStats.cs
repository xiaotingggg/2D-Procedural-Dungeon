/*******************************************************************************
File:      EnemyStats.cs
Author:    Victor Cecci
DP Email:  victor.cecci@digipen.edu
Date:      12/5/2018
Course:    CS186
Section:   Z

Description:
    This component controls all behaviors for enemies in the game.

*******************************************************************************/
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public GameObject EnemyHealthBarPrefab;
    private GameObject HealthBar;
    private HealthBar HealthBarComp;

    public GameObject HealthBoost;
    public GameObject GoldKeyPrefab;
    public GameObject CoinPrefab;

    [Header("Splitter Settings")]
    public bool IsSplitter = false;
    public GameObject[] SpawnOnDeathPrefabs;
    public GameObject SplitEnemyPrefab;


    public int StartingHealth = 3;
    public int Health
    {
        get { return _Health; }

        set
        {
            HealthBarComp.Health = value;
            _Health = value;
        }

    }
    private int _Health;

    

    private EnemyData enemyData;

    // Start is called before the first frame update
    void Start()
    {
        enemyData = GetComponent<EnemyData>();


        //Initialize enemy health bar
        HealthBar = Instantiate(EnemyHealthBarPrefab);
        HealthBar.GetComponent<ObjectFollow>().ObjectToFollow = transform;
        HealthBarComp = HealthBar.GetComponent<HealthBar>();
        HealthBarComp.MaxHealth = StartingHealth;
        HealthBarComp.Health = StartingHealth;
        Health = StartingHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        var bullet = col.GetComponent<BulletLogic>();
        if (bullet != null && bullet.Team == Teams.Player)
        {
            Health -= bullet.Power;

            if (Health <= 0)
            {
                Split();
                DropReward();

                Destroy(gameObject);
                
            }
        }

       
    }

    private void Split()
    {
        Debug.Log("Splitting at: " + transform.position);

        if (IsSplitter && SpawnOnDeathPrefabs != null && SpawnOnDeathPrefabs.Length > 0)
        {
            foreach (GameObject prefab in SpawnOnDeathPrefabs)
            {
                Vector3 offset = (Vector2)Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = transform.position + offset;
                Debug.Log("Spawning small enemy at: " + spawnPos);
                Instantiate(prefab, spawnPos, Quaternion.identity);
            }
        }
    }


    private void DropReward()
    {
        if (enemyData == null)
        {
            //Debug.LogWarning($"Missing enemyData on {gameObject.name}");
            return;
        }

        //Debug.Log($"[DropReward] Enemy {gameObject.name} | Difficulty: {enemyData.difficulty}");

        switch (enemyData.difficulty)
        {
            
            case EnemyDifficulty.Easy:
                //Debug.Log("Spawning HealthBoost for EASY");
                if (HealthBoost != null)
                    Instantiate(HealthBoost, transform.position, Quaternion.identity);
                break;

            case EnemyDifficulty.Medium:
            case EnemyDifficulty.Hard:
                //Debug.Log("Spawning CoinPrefab for MEDIUM");
                if (CoinPrefab != null)
                {
                    GameObject coin = Instantiate(CoinPrefab, transform.position, Quaternion.identity);
                    coin.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
                }
                
                break;

            case EnemyDifficulty.Boss:
                if (GoldKeyPrefab != null)
                    Instantiate(GoldKeyPrefab, transform.position, Quaternion.identity);
                break;

                // Trivial drops nothing
        }
    }


    private void OnDestroy()
    {
        Destroy(HealthBar);
    }
}
