using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    [SerializeField] float enemySpeed = 5f;
    [SerializeField] float enemyMaxHP;
    float enemyHp;
    [SerializeField] float attackRange = 1.7f;
    [SerializeField] float cooldownAttack = 1.5f;
    float timerAttack = 0f;
    [SerializeField] Player _target;

    public bool melee=true;

    Vector3 dir;
    

    private void Awake()
    {
        enemyHp = 100;//enemyMaxHpP
    }
    // Start is called before the first frame update
    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {

    }
    private void FixedUpdate()
    {
        dir = _target.transform.position - transform.position;
        float distance = dir.magnitude;
        if (attackRange > distance)
        {
            AttackToTarget();
        }
        else
        {
            MoveToTarget();
        }
    }

    public void InitializeEnemy(float newHp, float newRange, float newSpeed, Player newTarget)
    {
        enemyHp = newHp;
        attackRange = newRange;
        enemySpeed = newSpeed;
        _target = newTarget;
    }

    void MoveToTarget()
    {
        transform.position += dir.normalized * enemySpeed * Time.deltaTime;
    }
    void AttackToTarget()
    {
        float enemyDmg = Random.Range(10f, 20f);
        if (Time.time - timerAttack > cooldownAttack)
        {
            //Debug.Log("Ataque Melee: " + enemyDmg);
            _target.GetDamage();
            timerAttack = Time.time;
        }        
    }
    public void GetDamage(float dmg)
    {
        Debug.Log($"enemigo herido {dmg}");
        enemyHp -= dmg;
        if (enemyHp <= 0)
        {
            Destroy(gameObject);
            orbSpawn(UnityEngine.Random.Range(1,4));
        }
    }

    void orbSpawn(int orbsAmount)
    {
        for (int i = 0; i < orbsAmount; i++)
        {
            scrapOrbs newOrb = Instantiate(_target.orbPrefab, new Vector3(transform.position.x + UnityEngine.Random.Range(-3f, 3f), transform.position.y + UnityEngine.Random.Range(-3f, 3f), 0), Quaternion.identity);
            newOrb.InitializeOrb(10f, 15f,_target,_target.transform, 5);

        }
    }
}
