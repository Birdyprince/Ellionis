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
    private float speed = 4.5f;
    private float checkRadius = 8;
    private float attackRadius = 3;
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
    private int MaxHealth = 200;
    private bool isInvincible;

    public Health_barBehavior healthbar;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float blinkDuration = 0.4f;
    private bool isArmorBlinking = false;
    
    private Collider2D[] _collisions = new Collider2D[10];
    [SerializeField] private LayerMask playerBulletLayer;
    
    
    private GameObject closestPlayer;

    private void Start()
    {
        Health = MaxHealth;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        isAlive = true;
        anim.SetBool("wait", true);
        anim.SetBool("IsAlive", true);
        anim.SetBool("Invicible", false);
        StartCoroutine(invincibleLoop());

    }

    
    private void Update()
    {
        if (!isAlive) return;
        
        // DAMAGE 
        
        Physics2D.OverlapCircleNonAlloc(transform.position, 1f, _collisions, playerBulletLayer);

        foreach (Collider2D hit in _collisions)
        {
            if (hit != null && hit.CompareTag("Bullet") && !isInvincible)
            {
                TakeDamage(hit.gameObject.GetComponent<BulletScript>().Damage);
                Destroy(hit.gameObject);
                StartCoroutine(BlinkSprite());
            }
        }
        
        ///////////////////////
        
        
        
        var position = transform.position;

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        if (players.Length > 0)
        {
            closestPlayer = players[0];
            float minDistance = Vector3.Distance(transform.position, players[0].transform.position);
            for (int i = 1; i < players.Length; i++)
            {
                float distance = Vector3.Distance(transform.position, players[i].transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestPlayer = players[i];
                }
            }
            IsInChaseRange = minDistance <= checkRadius;
            IsInAttackRange = minDistance <= attackRadius;

            dir = closestPlayer.transform.position - position;
            dir = dir.normalized;
            movement = IsInChaseRange && !IsInAttackRange ? dir : Vector2.zero;

            // Flip the enemy sprite to face the player
            if (IsInChaseRange)
            {
                if (closestPlayer.transform.position.x < transform.position.x)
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

            if (attackSpeed <= time_attack && closestPlayer.GetComponent<CharacterCore>().Health > 0)
            {
                closestPlayer.GetComponent<CharacterCore>().TakeDamage();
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

    private void FixedUpdate()
    {
        if (!isAlive)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            return;
        };
        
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
    
    void TakeDamage(int amount)
    {
        Health -= amount;
        if (Health <= 0)
            Die();
    }

    private void Die()
    {
        isAlive = false;
        anim.SetTrigger("death");
        Destroy(gameObject, 1f);
    }
    
    private IEnumerator BlinkSprite()
    {
        spriteRenderer.color = new Color(1f, 0f, 0f, 1f); // Alpha à 0 (transparent)
        yield return new WaitForSeconds(.1f);
        spriteRenderer.color = new Color(1f, 1f, 1f, 1f); // Alpha à 1 (opaque)
        yield return new WaitForSeconds(.1f);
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
}
