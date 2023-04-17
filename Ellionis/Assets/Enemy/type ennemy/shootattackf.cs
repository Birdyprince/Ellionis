using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;
using UnityEngine.Serialization;

public class shootattackf: MonoBehaviour
{
    public float speed;
    public float minimundistance;
    public GameObject projectile;
    public float timebetweenshots;
    private float nextshottime;
    private float checkRadius = 4;
    private float attackRadius = 2;
    private Rigidbody2D rb;
    private bool shouldRotate;
    
    private float angle = 0;
    private Animator anim;
    private Vector2 movement;
    public Vector3 dir;
    public int maxhealth = 100;
    public int currenthealth;

    [FormerlySerializedAs("whatIsPlayer")] public LayerMask isPlayer;

    private float attackSpeed = 1f;
    private float time_attack;
    private bool IsInAttackRange;
    private bool IsInChaseRange;
    private int durationoftheattack;
    private bool IsAlive;
    private int Health;
    private int MaxHealth = 5;
    private bool isRecovering;
    public float projectileSpawnOffset = 0.8f;  // projectile a gauche plus au moins 
    public float projectileHeightOffset = 0.5f; // hauteur du projectile 
    // test :
    //public Health_bar_script HealthBar;

    private void Start()
    {
        Health = maxhealth; 
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        anim.SetBool("wait", true);
        anim.SetBool("IsAlive", true);
        anim.SetBool("hit", false);
        anim.SetBool("distanceattacking", false);
        currenthealth = maxhealth;
       // HealthBar.SetMaxHealth(maxhealth);
        GetComponent<SpriteRenderer>().flipX = false;
    }

    private Transform GetPlayer(float range)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, range, isPlayer);
        float minDistance = Mathf.Infinity;
        Transform closestPlayer = null;

        foreach (var collider in colliders)
        {
            float distance = Vector3.Distance(transform.position, collider.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestPlayer = collider.transform;
            }
        }

        return closestPlayer;
    }

    private void Update()
    {
        if (isRecovering) return;
        Transform player = GetPlayer(minimundistance);
        float distance = Vector3.Distance(transform.position, player.position);

        IsInChaseRange = distance <= checkRadius;
        IsInAttackRange = distance <= attackRadius;

        if (player != null)
        {
            if (Time.time > nextshottime && !IsInAttackRange)
            {
                
                anim.SetBool("distanceattacking", true);
                Vector2 projectileDirection = GetProjectileDirection();
                float projectileAngle = Mathf.Atan2(projectileDirection.y, projectileDirection.x) * Mathf.Rad2Deg;
                Vector3 spawnPosition = transform.position + (Vector3)projectileDirection * projectileSpawnOffset - new Vector3(0, projectileHeightOffset, 0);
                GameObject bullet = Instantiate(projectile, spawnPosition, Quaternion.Euler(new Vector3(0, 0, projectileAngle)));
                nextshottime = Time.time + timebetweenshots;
                Destroy(bullet, 3);
            }
            else
            {
                anim.SetBool("distanceattacking", false);
            }
            
            IsInChaseRange = distance <= checkRadius;
            IsInAttackRange = distance <= attackRadius;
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

            dir = player.position - transform.position;
            dir = dir.normalized;
            movement = IsInChaseRange && !IsInAttackRange ? dir : Vector2.zero;

            if (IsInChaseRange && IsInAttackRange)
            {
                anim.SetBool("distanceattacking", false);
                anim.SetBool("melleattacking", true);
                if (attackSpeed <= time_attack)
                {
                    player.GetComponent<CharacterCore>().Health -= 1;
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
                anim.SetBool("melleattacking", false);
                time_attack = 0;
            }

            //anim.SetFloat("X", dir.x);
            anim.SetFloat("Speed", movement.magnitude);
        }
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
            StartCoroutine(DestroyAfterDelay(0.8f));
        }
        else
        {
            StartCoroutine(RecoverAfterDelay(0.6f));
        }
    }
    
    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
    
    private IEnumerator RecoverAfterDelay(float delay)
    {
        isRecovering = true;
        yield return new WaitForSeconds(delay);
        anim.SetBool("hit", false);
        isRecovering = false;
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
    private Vector2 GetProjectileDirection()
    {
        return GetComponent<SpriteRenderer>().flipX ? Vector2.right : Vector2.left;
    }

    private void MoveCharacter()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}
