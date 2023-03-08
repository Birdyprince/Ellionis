using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class death : MonoBehaviour
{
    public int detectionRadius = 5; 
  public float moveSpeed = 5f;
    public float summonRange = 10f;
    public float attackRange = 2f;
    public float teleportRange = 5f;
    public float capacityTime = 8f;
    public int maxHealth = 100;
    public int damage = 1;
    public Animator animator;
    public CircleCollider2D attackCollider;

    private Transform player;
    private Rigidbody2D rb;
    private int currentHealth;
    private bool isSummoned = false;
    private bool isAttacking = false;
    private bool isTeleporting = false;
    private bool isDead = false;
    
    // SOUTENANCE
    private bool active = false;
    
    private void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        attackCollider.enabled = false;
    }

    private void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
            return;
        }
        
        if (!active)
        {
            if (Input.GetKeyDown(KeyCode.I))
                active = true;
        }
        else if (active)
            if (Input.GetKeyDown(KeyCode.I))
                active = false;
        
        if (!active) return;
        
        if (isDead)
        {
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (!isSummoned && distanceToPlayer <= summonRange)
        {
            Summon();
            return;
        }

        if (distanceToPlayer <= attackRange)
        {
            //Attack();
        }
        else
        {
            Wait();
        }

        if (!isTeleporting && Time.time % capacityTime <= 0.1f)
        {
            StartCoroutine(TeleportAttack());
        }
    }

    private void Summon()
    {
        isSummoned = true;
        animator.SetTrigger("Summonv1");
    }

    private void Attack()
    {
        isAttacking = true;
        animator.SetTrigger("IsAttacking");

        Vector3 direction = (player.position - transform.position).normalized;
        rb.velocity = new Vector2(direction.x * moveSpeed, direction.y * moveSpeed);

        if (!attackCollider.enabled)
        {
            attackCollider.enabled = true;
        }

        // Flip the sprite horizontally if the enemy is moving to the left of the player
        if (direction.x < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
        else
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
    }

    private void Wait()
    {
        isAttacking = false;
        //animator.SetBool("IsAttacking", false);

        if (rb.velocity != Vector2.zero)
        {
            rb.velocity = Vector2.zero;
        }
    }

    private IEnumerator TeleportAttack()
    {
        isTeleporting = true;
        animator.SetTrigger("Skillv1");

        yield return new WaitForSeconds(0.5f);

        Vector2 teleportPosition = (Vector2)player.position + Random.insideUnitCircle.normalized * teleportRange;
        transform.position = teleportPosition;

        yield return new WaitForSeconds(0.5f);

        Attack();
        isTeleporting = false;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        animator.SetTrigger("Death2");
        Destroy(gameObject, 1f);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}


