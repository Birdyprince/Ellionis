using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Serialization;

public class Skeleton : MonoBehaviour
{
    // Start is called before the first frame update
    public float speed = 4;
    private Transform target;
    public float checkRadius = 5;
    public float AttackRadius = 2; 
    private Rigidbody2D rb;
    public bool shouldRotate;

    private Animator anim;
    private Vector2 movement;
    [FormerlySerializedAs("direction")] public Vector3 dir;

    public LayerMask whatIsPlayer;

    private bool IsInAttackRange;
    private bool IsInChaseRange;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
    }


    private void Update()
    {
        anim.SetBool("IsRunning", IsInChaseRange);

        IsInChaseRange = Physics2D.OverlapCircle(transform.position, checkRadius, whatIsPlayer);
        IsInAttackRange = Physics2D.OverlapCircle(transform.position, AttackRadius, whatIsPlayer);
        
        
        dir = target.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        dir.Normalize();
        movement = dir;
        if (shouldRotate)
        {

            anim.SetFloat("X", dir.x);
            anim.SetFloat("Y", dir.y);
        }
    }


    private void FixedUpdate()
    {
        if (IsInChaseRange && !IsInAttackRange)
        {
            MoveCharacter(movement);
        }

        if (IsInAttackRange)
        {
            rb.velocity = Vector2.zero;
        }

    }

    private void MoveCharacter(Vector2 dir)
    {
        rb.MovePosition((Vector2)transform.position + (dir * speed * Time.deltaTime));
    }
    
}
