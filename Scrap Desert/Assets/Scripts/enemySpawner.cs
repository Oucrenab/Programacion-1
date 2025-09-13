using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemySpawner : MonoBehaviour
{
    [SerializeField] MeleeEnemy enemyPrefab;
    [SerializeField] RangeEnemy rangePrefab;
    [SerializeField] Player player;
    

    [SerializeField] float spawnCooldown;

    [SerializeField] float meleeMaxHp;
    [SerializeField] float meleeDistance;
    [SerializeField] float meleeSpeed;
    [SerializeField] float rangeMaxHp;
    [SerializeField] float rangeDistance;
    [SerializeField] float rangeSpeed;
    bool melee;

    float lastSpawned;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if(Time.time - lastSpawned > spawnCooldown)
        {
            if(Random.Range(0, 2)==1)melee = true;
            else melee = false;
            SpawnEnemy();
            spawnCooldown=Random.Range(1, 5f);
        }
        
    }

    void SpawnEnemy()
    {
        if (player.allEnemies.Length > 20) return;
        if (melee)
        {
            MeleeEnemy newEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            newEnemy.InitializeEnemy(meleeMaxHp, meleeDistance, meleeSpeed, player);
        }
        else 
        {
            RangeEnemy newEnemy = Instantiate(rangePrefab, transform.position, Quaternion.identity);
            newEnemy.InitializeEnemy(rangeMaxHp, rangeDistance, rangeSpeed, player);
        }
        lastSpawned = Time.time;
    }
}
