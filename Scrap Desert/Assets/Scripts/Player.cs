using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Player : MonoBehaviour
{
    [SerializeField] float speed,coolDown,atkSpeed;
    [SerializeField] scrapBall ballPrefab;
    [SerializeField] public scrapOrbs orbPrefab;
    [SerializeField] PlayerAttack attackPrefab;

    Rigidbody2D playerRgbd;
    Vector2 direction;
    [SerializeField] float moveSpeed;
    [SerializeField] float meleeDmg;
    [SerializeField] float meleeLifeTime;
    [SerializeField] float bulletDmg;
    [SerializeField] float bulletSpeed;
    [SerializeField] float bulletLifeTime;
    [SerializeField] float invencibility;

    [SerializeField]public GameObject[] allEnemies;
    [SerializeField] GameObject nearestEnemy;
    public Transform target;
    float distance, nearestDistance = 10000000;

    [SerializeField] Transform attackSpawner;
    Vector2 lastDirection;

    float lastShotTime = -1;
    float lastAttackTime = -1;
    float lastDamaged = -1;

    
    float xAxis, yAxis;
    
    // Start is called before the first frame update
    void Start()
    {
        playerRgbd = GetComponent<Rigidbody2D>();
        findNearestEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        findNearestEnemy();
        direction.x = Input.GetAxisRaw("Horizontal");
        direction.y = Input.GetAxisRaw("Vertical");

        if (direction.x != 0 || direction.y != 0)
        {
            lastDirection= direction;
        }

        Movement();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if(Time.time - lastShotTime > coolDown) 
            {
                Shoot();
            }
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (Time.time - lastAttackTime > atkSpeed)
            {
                Attack();
            }
        }
        if (Input.GetKeyDown(KeyCode.L)) orbSpawn();

    }

    

    void Movement()
    {
        playerRgbd.MovePosition(playerRgbd.position + direction.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    void Shoot()
    {
        if (allEnemies.Length == 0) return;
        scrapBall newBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);
        newBall.InitializeBall(bulletSpeed, bulletLifeTime, this, target,bulletDmg);
        lastShotTime = Time.time;
    }

    public void findNearestEnemy()
    {
        allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (allEnemies.Length == 0) return;

        for (int i = 0; i < allEnemies.Length; i++)
        {
            distance = Vector2.Distance(this.transform.position, allEnemies[i].transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = allEnemies[i];
            }
        }
        target = nearestEnemy.transform;
        nearestDistance = 10000000;
    }

    void Attack()
    {
        attackSpawner.localPosition = new Vector3(lastDirection.x, lastDirection.y, 0);
        PlayerAttack newAttack = Instantiate(attackPrefab, attackSpawner.position, Quaternion.identity);
        newAttack.transform.right = lastDirection;
        newAttack.InitializeAttack(meleeDmg,meleeLifeTime,this,attackSpawner);
        lastAttackTime = Time.time;
    }

    void orbSpawn()
    {
        scrapOrbs newOrb = Instantiate(orbPrefab, new Vector3(transform.position.x+UnityEngine.Random.Range(-3f,3f),transform.position.y+UnityEngine.Random.Range(-3f,3f),0), Quaternion.identity);
        newOrb.InitializeOrb(5f, 15f, this,this.transform,5);
    }

    public void AddMana(int manaPoints)
    {
        Debug.Log($"{manaPoints} mana points added");
    }

    public void OnAttackDamage()
    {
        Debug.Log("Ataque melee hizo dmg");
    }

    public void GetDamage()
    {
        if (Time.time - lastDamaged < invencibility) return;
        Debug.Log("Recibiste DMG");
        lastDamaged = Time.time;
    }
}
