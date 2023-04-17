using System.Collections;
using System.Collections.Generic;
using Photon.Pun.Demo.Asteroids;
using UnityEngine;
 
public class CrowLife : MonoBehaviour
{
    public int Health { get; protected set; } = 100;
    public float hitColorDuration = 0.1f;
    public AudioClip hitSound;

    [SerializeField] private Animator _animator;
    
    private SpriteRenderer spriteRenderer;
    private ParticleSystem deathEffectPS;
   
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        deathEffectPS = GetComponent<ParticleSystem>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            TakeDamage(1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            Bullet bullet = other.gameObject.GetComponent<Bullet>();
            if (bullet != null)
            {
                TakeBulletDamage(bullet.damage);
                Destroy(other.gameObject);
            }
        }
    }

    private void TakeDamage(int amount)
    {
        Health -= amount;
        //AudioManager.instance.PlaySound(hitSound); => pour rajouter du son 
        StartCoroutine(FlashRed());
        if (Health <= 0)
        {
            Die();
        }
    }

    private void TakeBulletDamage(int amount)
    {
        Health -= amount;
        //AudioManager.instance.PlaySound(hitSound); => same 
        StartCoroutine(FlashRed());
        if (Health <= 0)
        {
            //Die();
        }
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(hitColorDuration);
        spriteRenderer.color = Color.white;
    }

    private void Die()
    {
        deathEffectPS.Play();
        Destroy(gameObject, 3f);
    }
}


