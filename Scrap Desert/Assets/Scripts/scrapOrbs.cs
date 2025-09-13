using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class scrapOrbs : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Transform target;
    float speed, lifeTime;
    
    [SerializeField]int manaAmount;

    Vector3 dir;


    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject,lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        dir = target.position - transform.position;
        OrbMovement();
    }

    public void InitializeOrb(float newSpeed, float newLifeTime, Player myPlayer,Transform newTarget,int newManaAmount)
    {
        speed = newSpeed;
        lifeTime = newLifeTime;
        player = myPlayer;
        target = newTarget;
        manaAmount = newManaAmount;
    }

    void OrbMovement()
    {
        transform.position += dir.normalized * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            player.AddMana(manaAmount);
            Destroy(gameObject);
        }
    }
}
