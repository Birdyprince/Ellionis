using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Realtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

public class Rotationskelete : MonoBehaviour
{
    private float speed = 1;
    private float checkRadius = 8;
    private float attackRadius = 2;
    private Rigidbody2D rb;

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
    private int MaxHealth = 5;

    public Health_barBehavior Healthbar;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        IsAlive = true;
        Health = MaxHealth;
        anim.SetBool("wait", true);
        anim.SetBool("IsVisible", true);
        anim.SetBool("IsAlive", true);
        anim.SetBool("hit", false);
        GetComponent<SpriteRenderer>().flipX = false; // Change flipX to false for sprite whose head is on the left
    }

    void TakeDamage()
    {
        anim.SetBool("hit", true);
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

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            float distance = Vector3.Distance(position, player.transform.position);

            IsInChaseRange = distance <= checkRadius;
            IsInAttackRange = distance <= attackRadius;

            dir = player.transform.position - position;
            dir = dir.normalized;
            movement = IsInChaseRange && !IsInAttackRange ? dir : Vector2.zero;

            // Flip the enemy sprite to face the player
            if (IsInChaseRange)
            {
                if (player.transform.position.x < transform.position.x)
                {
                    GetComponent<SpriteRenderer>().flipX =
                        false; // Change flipX to false for sprite whose head is on the left
                }
                else
                {
                    GetComponent<SpriteRenderer>().flipX =
                        true; // Change flipX to true for sprite whose head is on the right
                }
            }
        }
        else
        {
            IsInChaseRange = false;
            IsInAttackRange = false;
            movement = Vector2.zero;
        }

        if (IsInChaseRange && IsInAttackRange)
        {
            anim.SetBool("IsAttacking", true);
            anim.SetBool("hit", false);

            if (attackSpeed <= time_attack && player.GetComponent<CharacterCore>().Health > 0)
            {
                TakeDamage();
                time_attack = 0;
            }
            else
            {
                time_attack += Time.deltaTime;
            }
        }
        else
        {
            anim.SetBool("hit", false);
            anim.SetBool("IsAttacking", false);
            time_attack = 0;
        }

        // anim.SetFloat("X", dir.x);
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
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}

