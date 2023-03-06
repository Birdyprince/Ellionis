using System.Collections;
using System.Collections.Generic;
using Photon.Pun.Demo.Asteroids;
using UnityEngine;
 
public class Enemy_life_n1 : MonoBehaviour
{
    public int initialLife = 10;
    public float hitColorDuration = 0.1f;
    public AudioClip hitSound;
    public GameObject deathEffect;

    private int life;
    private SpriteRenderer spriteRenderer;
   

    private void Start()
    {
        life = initialLife;
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        life -= amount;
        //AudioManager.instance.PlaySound(hitSound); => pour rajouter du son 
        StartCoroutine(FlashRed());
        if (life <= 0)
        {
            Die();
        }
    }

    private void TakeBulletDamage(int amount)
    {
        life -= amount;
        //AudioManager.instance.PlaySound(hitSound); => same 
        StartCoroutine(FlashRed());
        if (life <= 0)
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
        Destroy(gameObject);
        Instantiate(deathEffect, transform.position, Quaternion.identity);
    }
}


