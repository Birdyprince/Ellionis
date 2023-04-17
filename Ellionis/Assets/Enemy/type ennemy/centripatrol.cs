using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class centripatrol : MonoBehaviour
{
    // Rotationskelete variables
    private float speed = 1;
    private float checkRadius = 8;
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
    private bool IsAlive;
    private int Health;
    private int MaxHealth = 5;

    public Health_barBehavior Healthbar;

    // Patrol variables
    public float patrolSpeed;
    public Transform[] patrolPoint;
    public float waitTime;
    private int currentPointIndex = 0;
    private bool once = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        IsAlive = true;
        Health = MaxHealth;
        anim.SetBool("IsVisible", true);
        anim.SetBool("IsAlive", true);
        anim.SetBool("hit", false);
        GetComponent<SpriteRenderer>().flipX = false;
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

            if (IsInChaseRange && !IsInAttackRange)
            {
                movement = dir;
            }
            else
            {
                movement = Vector2.zero;
            }

            if (IsInChaseRange)
            {
                GetComponent<SpriteRenderer>().flipX =
                    player.transform.position.x < transform.position.x ? false : true;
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
        anim.SetFloat("Speed", movement.magnitude);

        // Patrol Update
        if (!IsInChaseRange && !IsInAttackRange)
        {
            if (transform.position != patrolPoint[currentPointIndex].position)
            {
                transform.position = Vector2.MoveTowards(transform.position, patrolPoint[currentPointIndex].position,
                    patrolSpeed * Time.deltaTime);
            }
            else
            {
                if (once == false)
                {
                    once = true;
                    StartCoroutine(Wait());
                }
            }
        }
    }

    // Patrol methods
        private IEnumerator Wait()
        {
            yield return new WaitForSeconds(waitTime);
            if (currentPointIndex + 1 < patrolPoint.Length)
            {
                currentPointIndex++;
            }
            else
            {
                currentPointIndex = 0;
            }

            once = false;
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
