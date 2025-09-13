using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{

    float speed = 5;
    float lifeTime = 10.5f;

    RangeEnemy owner;


    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }

    public void InitializeBullet(float newSpeed, float newLifeTime, RangeEnemy myOwner)
    {
        speed = newSpeed;
        lifeTime = newLifeTime;
        owner = myOwner;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player target = collision.gameObject.GetComponent<Player>();
        if (target)
        {
            target.GetDamage();
        }
        Destroy(gameObject);
    }

}
