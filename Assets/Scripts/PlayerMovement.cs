using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Rigidbody2D rb;
    Vector2 move;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       rb = GetComponent<Rigidbody2D>();
       animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");
        animator.SetFloat("X", move.x);
        animator.SetFloat("Y", move.y);
        animator.SetFloat("Speed", move.magnitude);
        Vector2 newPosition = rb.position + move * speed * Time.fixedDeltaTime;
        
        
        rb.MovePosition(rb.position+move * speed * Time.fixedDeltaTime);
    }
}                  