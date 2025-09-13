using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] float damage, lifeTime;
    [SerializeField] Player player;
    [SerializeField] Transform attackSpawner;

    bool melee;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(this.gameObject, 0.2f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = attackSpawner.transform.position;
    }

    public void InitializeAttack(float newDmg, float newLifeTime,Player myPlayer, Transform mySpawner)
    {
        damage = newDmg;
        lifeTime = newLifeTime;
        player = myPlayer;
        attackSpawner = mySpawner;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        MeleeEnemy enemy = collision.gameObject.GetComponent<MeleeEnemy>();
        RangeEnemy rangeEnemy = collision.gameObject.GetComponent<RangeEnemy>();

        if (collision.gameObject.GetComponent<MeleeEnemy>())
        {
            melee = true;
        }
        if (collision.gameObject.GetComponent<RangeEnemy>())
        {
            melee = false;
        }

        if (collision.tag == "Enemy")
        {
            //Debug.Log("intento de dmg");
            player.OnAttackDamage();
            if (melee) enemy.GetDamage(damage);
            else rangeEnemy.GetDamage(damage);

        }
    }

}
