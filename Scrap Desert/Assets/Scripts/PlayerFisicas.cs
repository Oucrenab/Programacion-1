using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerFisicas : MonoBehaviour
{
    public Rigidbody2D playerRgbd;
    //MOVIMIENTO
    [SerializeField] float moveSpeed = 7f;
    Vector2 movement;
    void Start()
    {
        playerRgbd = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        //Inputs movement
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        
    }
    void FixedUpdate()
    {
        Movement();
    }
    void Movement()
    {
        playerRgbd.MovePosition(playerRgbd.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}
