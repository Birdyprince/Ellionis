using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class take_dommage : MonoBehaviour
{

public int initialHealth = 10;
    public float invincibilityDuration = 1f;
    public AudioClip hitSound;
    public AudioClip deathSound;
    public GameObject deathEffect;

    private int health;
    private bool isInvincible;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        health = initialHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private IEnumerator Blink()
    {
        isInvincible = true;
        for (int i = 0; i < 5; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        isInvincible = false;
    }
    private IEnumerator Invincibility()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }
}
