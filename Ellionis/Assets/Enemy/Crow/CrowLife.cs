using System.Collections;
using System.Collections.Generic;
using Photon.Pun.Demo.Asteroids;
using UnityEngine;
 
public class CrowLife : MonoBehaviour
{
    public int Health { get; protected set; } = 200;
    public int MaxHealth { get; protected set; } = 200;
    public float hitColorDuration = 0.1f;
    public AudioClip hitSound;

    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;

    private ParticleSystem deathEffectPS;
    private CrowScript _crowScript;
    
    private Collider2D[] _collisions = new Collider2D[10];
    [SerializeField] private LayerMask playerBulletLayer;
    public Health_barBehavior Healthbar;

    private void Awake()
    {
        deathEffectPS = GetComponent<ParticleSystem>();
        _crowScript = GetComponent<CrowScript>();
        Healthbar.SetHealth(Health, MaxHealth);
    }

    private void Update()
    {
        if (!_crowScript.active) return;
        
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
    }

    private void TakeDamage(int amount)
    {
        Health -= amount;
        Healthbar.SetHealth(Health, MaxHealth);
        if (Health <= 0)
            Die();
    }

    private void Die()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _crowScript.active = false;
        _animator.SetTrigger("Death");
        deathEffectPS.Play();
        Destroy(gameObject, 3f);
    }
    
    private IEnumerator BlinkSprite()
    {
        spriteRenderer.color = new Color(1f, 0f, 0f, 1f); // Alpha à 0 (transparent)
        yield return new WaitForSeconds(.1f);
        spriteRenderer.color = new Color(1f, 1f, 1f, 1f); // Alpha à 1 (opaque)
        yield return new WaitForSeconds(.1f);
    }
}


