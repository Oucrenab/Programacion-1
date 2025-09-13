using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class scrapBall : MonoBehaviour
{
    [SerializeField] RangeEnemy _rangeEnemy;
    [SerializeField] MeleeEnemy _meleeEnemy;
    [SerializeField]Transform target;
    [SerializeField] float remainingTime;
    float speed, lifeTime,damage;

    

    Player player;

    bool boosted, canMove, bounced,melee;

    Rigidbody2D _rgbd;

    Vector3 dir;
    // Start is called before the first frame update
    void Start()
    {
        _rgbd = GetComponent<Rigidbody2D>();
        gameObject.GetComponent<Rigidbody2D>().gravityScale = 0;
        gameObject.GetComponent<Collider2D>().isTrigger = false;
        canMove = true;
        Destroy(gameObject, 15f);
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            dir = target.position - transform.position;
            ballMovement();
        }
        if (remainingTime >= 0)
        {
            remainingTime-=Time.deltaTime;            
        }
        if(remainingTime<0)Destroy(gameObject);

    }

    

    public void InitializeBall(float newSpeed, float newLifeTime, Player myPlayer, Transform newTarget,float newDamage)
    {
        speed = newSpeed;
        remainingTime = newLifeTime;
        player = myPlayer;
        target = newTarget;
        damage = newDamage;
    }

    void ballMovement()
    {
        transform.position += dir.normalized * speed * Time.deltaTime;        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        
        MeleeEnemy _meleeEnemy = collision.gameObject.GetComponent<MeleeEnemy>();        
        RangeEnemy _rangeEnemy = collision.gameObject.GetComponent<RangeEnemy>();

        if (collision.gameObject.GetComponent<MeleeEnemy>())
        {
            melee = true;
        }
        if (collision.gameObject.GetComponent<RangeEnemy>())
        {            
            melee=false;
        }

        canMove = false;

        if (collision.gameObject.tag == "Enemy")
        {
            if (boosted)Destroy(gameObject);
            if (!bounced)
            {
                if (melee) _meleeEnemy.GetDamage(damage);
                else _rangeEnemy.GetDamage(damage);

                //stroy(collision.gameObject);
            }
            remainingTime = 0.4f;
            //if (boosted) return;
            if(!boosted)Bounce();
            
        }
        
        

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 7)
        {
            Boost();
        }
    }

    void Bounce()
    {
        if (boosted) return;
        bounced = true;
        //Destroy(gameObject, 1f);
        remainingTime = 1f;
        gameObject.GetComponent<Rigidbody2D>().gravityScale = 2;
        gameObject.GetComponent<Collider2D>().isTrigger=true;
        _rgbd.AddForce(transform.up * 10, ForceMode2D.Impulse);
    }
    
    void Boost()
    {
        if (boosted) return;
        if(player.allEnemies.Length<=0) return;
        canMove = true;
        bounced= false;
        gameObject.GetComponent<Rigidbody2D>().gravityScale = 0;
        gameObject.GetComponent<Collider2D>().isTrigger = false;
        player.findNearestEnemy();
        target = player.target;
        remainingTime = 6f;
        speed *= 1.5f;
        boosted = true;
    }    
}
