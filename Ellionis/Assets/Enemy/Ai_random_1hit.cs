using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Ai_random_1hit : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform target;
    private Animator anim;
    private Vector2 targetPosition;
    public float moveSpeed = 5f;
    public float attackRange = 2f;
    public float stopDistance = 0.2f;
    private float attackSpeed = 2f;
    private float time_attack;
    private bool isAttacking = false;

    private void Start() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        targetPosition = GetRandomPosition();
    }

    private void Update() {
        float distanceToPlayer = Vector2.Distance(transform.position, target.position);

        if (isAttacking) {
            if (distanceToPlayer > attackRange) {
                isAttacking = false;
                anim.SetBool("IsAttacking", false);
                targetPosition = GetRandomPosition();
            } else {
                if (time_attack >= attackSpeed) {
                    target.GetComponent<CharacterCore>().Health -= 1;
                    time_attack = 0;
                } else {
                    time_attack += Time.deltaTime;
                }
            }
        } else {
            if (distanceToPlayer <= attackRange) {
                isAttacking = true;
                anim.SetBool("IsAttacking", true);
                time_attack = attackSpeed;
            } else {
                MoveToTarget(targetPosition);
                if (Vector2.Distance(transform.position, targetPosition) < 0.1f) {
                    targetPosition = GetRandomPositionTowards(target.position);
                }
            }
        }

        anim.SetFloat("X", (target.position - transform.position).normalized.x);
        anim.SetFloat("Speed", rb.velocity.magnitude);
    }

    private void MoveToTarget(Vector2 position) {
        Vector2 direction = (position - (Vector2)transform.position).normalized;
        rb.velocity = direction * moveSpeed;
    }

    private Vector2 GetRandomPosition() {
        return new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
    }

    private Vector2 GetRandomPositionTowards(Vector2 position) {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        float distance = Random.Range(1f, 5f);
        return position + randomDirection * distance;
    }
}
