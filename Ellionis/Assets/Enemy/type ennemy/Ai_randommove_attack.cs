using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Ai_randommove_attack : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform target;
    private Animator anim;
    public Transform player;
    public float moveSpeed = 5f;
    public float attackRange = 2f;
    public float stopDistance = 0.2f;
    private float attackSpeed = 1f;
    private float time_attack;
    private Vector2 movement;
    public Vector3 dir;

    private Vector2 targetPosition;
    private bool moving = false;
    private float distanceToPlayer;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        targetPosition = GetRandomPosition();
    }

    void Update() {
        distanceToPlayer = Vector2.Distance(transform.position, target.position);

        if (distanceToPlayer <= attackRange) {
            moving = false;
            Attack();
        }
        else if (!moving) {
            targetPosition = GetRandomPosition();
            moving = true;
        }

        if (moving) {
            MoveToTarget();
        }
        anim.SetFloat("X", dir.x);
        anim.SetFloat("Speed", movement.magnitude);
    }

    void Attack()
    {
        anim.SetBool("IsAttacking", true);
        dir = (target.position - transform.position).normalized;
        movement = Vector2.zero;

        if (distanceToPlayer <= stopDistance) {
            rb.velocity = Vector2.zero;
            movement = Vector2.zero;
            if (time_attack >= attackSpeed)
            {
                target.GetComponent<CharacterCore>().Health -= 1;
                time_attack = 0;
            }
            else
            {
                time_attack += Time.deltaTime;
            }
        }
        else {
            rb.velocity = dir * moveSpeed;
            movement = rb.velocity.normalized;
        }
        moving = false;
    }

    void MoveToTarget() {
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        dir = (target.position - transform.position).normalized;
        movement = dir;

        if (Vector2.Distance(transform.position, targetPosition) < 0.1f) {
            moving = false;
        }
    }

    Vector2 GetRandomPosition() {
        return new Vector2(Random.Range(-5f, 5f), Random.Range(-5f, 5f));
    }
}
