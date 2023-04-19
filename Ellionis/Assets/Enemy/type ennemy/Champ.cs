using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;
using UnityEngine.Serialization;

public class Champ : MonoBehaviour
{
    private float speed = 4.5f;
    // private Transform target;
    private float checkRadius = 8;
    private float attackRadius = 2; 
    private Rigidbody2D rb;
    private bool shouldRotate;

    // private float angle = 0;
    private Animator anim;
    private Vector2 movement;
    public Vector3 dir;

    [FormerlySerializedAs("whatIsPlayer")] public LayerMask isPlayer;
    
    private Collider2D[] _detectedPlayers;
    private const float DetectionRadius = 8f;
    [SerializeField] private LayerMask playerLayer;

    private float attackSpeed = 1.3f;
    private float time_attack = 0f;
    
    private bool IsInAttackRange;
    private bool IsInChaseRange;
    private int durationoftheattack;
    private bool IsAlive;
    private int Health;
    private int MaxHealth = 150;
    private int WhichAttack;

    public Health_barBehavior Healthbar;
    [SerializeField] private AudioSource Bite_Sound;
    [SerializeField] private AudioSource Hit_Sound;
    
    private Collider2D[] _collisions = new Collider2D[10];
    [SerializeField] private LayerMask playerBulletLayer;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // SOUTENANCE
    private bool active = true;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        // target = GameObject.FindWithTag("Player").transform;
        IsAlive = true;
        Health = MaxHealth;
        anim.SetBool("IsAlive",true);
        Healthbar.SetHealth(Health, MaxHealth);
        WhichAttack = Random.Range(0, 3);
    }

    void TakeDamage(int amount)
    {
        Health -= amount;
        Healthbar.SetHealth(Health, MaxHealth);
        if (Health <= 0)
        {
            IsAlive = false;
            anim.SetBool("IsAlive",false);
            anim.SetTrigger("Death");
        }
        anim.SetTrigger("hit");
    }
    
    
    private void Update()
    {
        if (!IsAlive) return;
        
        // PRENDRE DES DEGATS
        Physics2D.OverlapCircleNonAlloc(transform.position, 1f, _collisions, playerBulletLayer);

        foreach (Collider2D hit in _collisions)
        {
            if (hit != null && hit.CompareTag("Bullet"))
            {
                TakeDamage(hit.gameObject.GetComponent<BulletScript>().Damage);
                Destroy(hit.gameObject);
                StartCoroutine(BlinkSprite());
            }
        }
        ///////////////////////
        
        _detectedPlayers = Physics2D.OverlapCircleAll(transform.position, DetectionRadius, playerLayer);
        
        foreach (Collider2D hit in _detectedPlayers)
            if (hit != null && hit.CompareTag("Player"))    // Set target
            {
                var position = transform.position;
                IsInChaseRange = Physics2D.OverlapCircle(position, checkRadius, isPlayer);
                IsInAttackRange = Physics2D.OverlapCircle(position, attackRadius, isPlayer);

                //float distance = Vector3.Distance(position, hit.transform.position);
        
               // IsInChaseRange = distance <= checkRadius;
                //IsInAttackRange = distance <= attackRadius;

                // angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        
        
                dir = hit.transform.position - position;
                dir = dir.normalized;
                movement = IsInChaseRange && !IsInAttackRange ? dir : Vector2.zero;
                if (IsInChaseRange && IsInAttackRange && IsAlive)
                {
                    anim.SetBool("IsAttacking", true);
                    anim.SetBool("Attack" + WhichAttack,true);
                    if (attackSpeed <= time_attack && hit.transform.GetComponent<CharacterCore>().Health > 0 ) 
                    {
                        
                        hit.transform.GetComponent<CharacterCore>().TakeDamage();
                        WhichAttack = Random.Range(0, 3);
                        anim.SetBool("Attack" + 0,false);
                        anim.SetBool("Attack" + 1,false);
                        anim.SetBool("Attack" + 2,false);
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
                if (Health > 0 )
                    anim.SetFloat("X", dir.x);
                anim.SetFloat("Speed", movement.magnitude);
            }
    }




    private void Destroy()
    {
        Destroy(gameObject);
    }

    private void Bite()
    {
        Bite_Sound.Play();
    }
    private void Hit()
    {
        Hit_Sound.Play();
    }
    

    private void FixedUpdate()
    {
        if (!IsAlive)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            return;
        }
        
        _detectedPlayers = Physics2D.OverlapCircleAll(transform.position, DetectionRadius, playerLayer);
        
        foreach (Collider2D hit in _detectedPlayers)
            if (hit != null && hit.CompareTag("Player"))    // Set target
            {
                if (IsInChaseRange && !IsInAttackRange && IsAlive)
                {
                    MoveCharacter();
                }

                else if (IsInAttackRange)
                {
                    if (rb.bodyType != RigidbodyType2D.Static) rb.velocity = Vector2.zero;
                }
            }

    }

    private void MoveCharacter()
    {
        rb.MovePosition(rb.position + movement * speed * Time.deltaTime);
    }
    
    private IEnumerator BlinkSprite()
    {
        spriteRenderer.color = new Color(1f, 0f, 0f, 1f); // Alpha à 0 (transparent)
        yield return new WaitForSeconds(.1f);
        spriteRenderer.color = new Color(1f, 1f, 1f, 1f); // Alpha à 1 (opaque)
        yield return new WaitForSeconds(.1f);
    }
}
