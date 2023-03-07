using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Realtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
public class Ice_golem : MonoBehaviour
{
    private float speed = 1f;
    private Transform target;
    private float checkRadius = 18f;
    private float attackRadius = 9f; 
    private Rigidbody2D rb;
    private bool shouldRotate;

    // private float angle = 0;
    private Animator anim;
    private Vector2 movement;
    public Vector3 dir;

    [FormerlySerializedAs("whatIsPlayer")] public LayerMask isPlayer;

    private float attackSpeed = 1f;
    private float time_attack = 0f;
    
    private bool IsInAttackRange;
    private bool IsInChaseRange;
    private int durationoftheattack;
    private bool IsAlive;
    private int Health;
    


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        IsAlive = true;
        Health = 10;
        anim.SetBool("IsVisible", true);
        anim.SetBool("IsAlive",true);

    }

    void TakeDamage()
    {
        Health -= 1;
        if (Health <= 0)
        {
            IsAlive = false;
            anim.SetBool("IsAlive", false);
            rb.bodyType = RigidbodyType2D.Static;
        }
    }
    
    
    private void Update()
    {
        
        var position = transform.position;
        // IsInChaseRange = Physics2D.OverlapCircle(position, checkRadius, isPlayer);
        // IsInAttackRange = Physics2D.OverlapCircle(position, attackRadius, isPlayer);

        float distance = Vector3.Distance(position, target.position);
        Debug.Log(distance);
        IsInChaseRange = distance <= checkRadius;
        IsInAttackRange = distance <= attackRadius;

        // angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        
        dir = target.position - position;
        dir = dir.normalized;
        
        movement = IsInChaseRange && !IsInAttackRange ? dir : Vector2.zero;

        if (IsInChaseRange && IsInAttackRange)
        {
            anim.SetBool("IsAttacking", true);
            if (attackSpeed <= time_attack && target.GetComponent<CharacterCore>().Health > 0 ) 
            {
                target.GetComponent<CharacterCore>().TakeDamage();
                time_attack = 0;
            }
            else
            {
                time_attack += Time.deltaTime;
            }
            

        }
        else
        {
            anim.SetBool("IsAttacking", false);
            time_attack = 0;
        }
            

        anim.SetFloat("X", dir.x);
        anim.SetFloat("Speed", movement.magnitude);
    }




    private void Destroy()
    {
        Destroy(gameObject);
    }
    
    
    

    private void FixedUpdate()
    {
        if (IsInChaseRange && !IsInAttackRange)
        {
            MoveCharacter();
        }

        if (IsInAttackRange)
        {
            
            rb.velocity = Vector2.zero;
        }

    }

    private void MoveCharacter()
    {
        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
    }
    
}
