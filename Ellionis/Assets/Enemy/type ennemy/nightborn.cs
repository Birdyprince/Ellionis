using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Realtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

public class nightborn : MonoBehaviour
{
    private float speed = 2;
    private float checkRadius = 6;
    private float attackRadius = 2;
    private Rigidbody2D rb;

    private Animator anim;
    private Vector2 movement;
    public Vector3 dir;

    public LayerMask isPlayer;

    private float attackSpeed = 1f;
    private float time_attack = 0f;

    private bool IsInAttackRange;
    private bool IsInChaseRange;
    private int durationoftheattack;
    private bool isAlive;
    private int Health;
    private int MaxHealth = 5;
    private bool isInvincible;

    public Health_barBehavior healthbar;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float blinkDuration = 0.4f;
    private bool isArmorBlinking = false;

    private void Start()
    {
        Health = MaxHealth;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        isAlive = true;
        Health = 100;
        anim.SetBool("wait", true);
        anim.SetBool("IsAlive", true);
        anim.SetBool("Invicible", false);
        StartCoroutine(invincibleLoop());

    }

    IEnumerator invincibleLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(6);
            isInvincible= true;
            anim.SetBool("Invicible", true);
            yield return new WaitForSeconds((float)1.5);
            anim.SetBool("Invicible", false);
            isInvincible= false;
        }
    }

    IEnumerator isBeingHit(float duration)
    {
        isArmorBlinking = true;
        float endTime = Time.time + duration;
        while (Time.time < endTime && isArmorBlinking)
        {
            spriteRenderer.color = Color.black;
            yield return new WaitForSeconds(blinkDuration);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(blinkDuration);
        }
        isArmorBlinking = false;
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
                    GetComponent<SpriteRenderer>().flipX = true;
                }
                else
                {
                    GetComponent<SpriteRenderer>().flipX = false;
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
            isBeingHit(blinkDuration);
            anim.SetBool("IsAttacking", false);
            time_attack = 0;
        }

        //anim.SetFloat("X", dir.x);
       anim.SetFloat("Speed", movement.magnitude);
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }

    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy();
    }

    private void FixedUpdate()
    {
        if (!isInvincible)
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
        else
        {
            rb.velocity = Vector2.zero;
        }
        
    }

    private void MoveCharacter()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
    void TakeDamage()
    {
        isBeingHit(blinkDuration);
        Health -= 1;
        if (Health <= 0)
        {
            isAlive = false;
            anim.SetBool("IsAlive", false);
            rb.bodyType = RigidbodyType2D.Static;
            StartCoroutine(DestroyAfterDelay(1f));
        }
    }
    
}
