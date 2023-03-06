using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;
using UnityEngine.Serialization;

public class Ai_shoot_attack : MonoBehaviour
{
    public float speed;
    public Transform target;
    public float minimundistance;
    public GameObject projectile;
    public float timebetweenshots;
    private float nextshottime;
    private float checkRadius = 4;
    private float attackRadius = 1; 
    private Rigidbody2D rb;
    private bool shouldRotate;

    private float angle = 0;
    private Animator anim;
    private Vector2 movement;
    public Vector3 dir;
    public int maxhealth =100;
    public int currenthealth; 

    [FormerlySerializedAs("whatIsPlayer")] public LayerMask isPlayer;

    private float attackSpeed = 1f;
    private float time_attack;
    private bool IsInAttackRange;
    private bool IsInChaseRange;
    private int durationoftheattack;
    
    // test :
    public Health_bar_script HealthBar;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        currenthealth = maxhealth;
        // bare de vie tjr :
        HealthBar.SetMaxHealth(maxhealth);
    }
    private void Update()
    {
        // test pour voir la barre de vie , a suprimer après :
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currenthealth -= 20;
        }
        HealthBar.SetHealth(currenthealth);
        // fin du test
        
        
        
        if (Time.time > nextshottime)
        {
            GameObject bullet =  Instantiate(projectile, transform.position, Quaternion.identity);
            nextshottime = Time.time + timebetweenshots;
            Destroy(bullet,3);
        }
        if (Vector2.Distance(transform.position, target.position) < minimundistance)
        {
            var position = transform.position;
            // IsInChaseRange = Physics2D.OverlapCircle(position, checkRadius, isPlayer);
            // IsInAttackRange = Physics2D.OverlapCircle(position, attackRadius, isPlayer);

            float distance = Vector3.Distance(position, target.position);
        
            IsInChaseRange = distance <= checkRadius;
            IsInAttackRange = distance <= attackRadius;

            // angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        
            dir = target.position - position;
            dir = dir.normalized;
            movement = IsInChaseRange && !IsInAttackRange ? dir : Vector2.zero;
            if (IsInChaseRange && IsInAttackRange)
            {
                anim.SetBool("IsAttacking", true);
                if (attackSpeed <= time_attack)
                {
                    target.GetComponent<CharacterCore>().Health -= 1;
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

