using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shoot_dodging : MonoBehaviour
{ 
    public float speed;
    public Transform target;
    public float minimumDistance;
    public GameObject projectile;
    public float timeBetweenShots;
    private float nextShotTime;
    public float dodgingSpeed;
    private bool isDodging = false;

    private void Update()
    {
        if (Time.time > nextShotTime)
        {
            GameObject bullet = Instantiate(projectile, transform.position, Quaternion.identity);
            nextShotTime = Time.time + timeBetweenShots;
            Destroy(bullet, 3);
        }

        if (Vector2.Distance(transform.position, target.position) < minimumDistance)
        {
            if (!isDodging)
            {
                StartCoroutine(Dodge());
            }
        }
        else
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }
    }

    IEnumerator Dodge()
    {
        isDodging = true;

        // Choose a random direction to dodge
        Vector3 dodgeDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f).normalized;

        // Move away from the player for a short time
        float timer = 0f;
        while (timer < dodgingSpeed)
        {
            transform.position -= dodgeDirection * speed * Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }

        isDodging = false;
    }
}