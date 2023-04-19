using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Photon.Pun;

public class CrowScript : MonoBehaviour
{ 
    public int Damage { get; protected set; } = 2;
    private float speed = 1.5f;
    
    private Transform target;
    private float dodgeDistance = 5f;

    public GameObject projectile;
    private float timeBetweenShots = 3.5f;
    private float nextShotTime = 0;
    private float _projSpeed = 2000f;
    private Vector2 _shootDirection;
    private Vector3 _shootPointPosition;

    private Collider2D[] _detectedPlayers;
    private const float DetectionRadius = 8f;
    [SerializeField] private LayerMask playerLayer;

    [SerializeField] private Rigidbody2D rb2d;
    [SerializeField] private Animator _animator;

    private Vector2 _lastPosition;
    private Vector2 _velocity;

    public bool active = true;
    
    private PhotonView _view;

    public event Action OnShoot;
    
    

    private void Awake()
    {
        _view = transform.GetComponent<PhotonView>();
        OnShoot += ShootRPC;
        
    }

    private void Update()
    {
        if (!active) return;
        
        _animator.SetFloat("Speed", _velocity.normalized.magnitude);
        
        _detectedPlayers = Physics2D.OverlapCircleAll(transform.position, DetectionRadius, playerLayer);
        
        foreach (Collider2D hit in _detectedPlayers)
            if (hit != null && hit.CompareTag("Player"))        // Set target
            {
                _animator.SetFloat("Orientation", (hit.transform.position - transform.position).normalized.x);
                
                if (Time.time > nextShotTime)
                {
                    nextShotTime = Time.time + timeBetweenShots;
                    
                    speed = .2f;
                    if (target is null || target != hit.transform)
                        target = hit.transform;
                    
                    _animator.SetTrigger("Attack");
                }
            }
    }

    private void FixedUpdate()
    {
        if (!active) return;
        
        if (_detectedPlayers is null) return;
        foreach (Collider2D hit in _detectedPlayers)
            if (hit != null && hit.CompareTag("Player"))        // Set target
            {
                float distance = Vector2.Distance(transform.position, hit.transform.position);  // Distance entre le personnage et l'ennemi
                
                if (distance < dodgeDistance)                   // DODGE
                {
                    Vector2 direction = (transform.position - hit.transform.position).normalized;
                    rb2d.MovePosition(rb2d.position + direction * speed * Time.fixedDeltaTime);
                }
                else if (distance > dodgeDistance + 0.1f)       // CHASING
                {
                    Vector2 direction = (transform.position - hit.transform.position).normalized;
                    rb2d.MovePosition(rb2d.position - direction * speed * Time.fixedDeltaTime);
                }
            }
        
        Vector2 currentPosition = rb2d.position;
        _velocity = (currentPosition - _lastPosition) / Time.fixedDeltaTime;
        _lastPosition = currentPosition;
    }

    
    
    
    private void Shoot()
    {
        OnShoot?.Invoke();
        // _view.RPC("ShootRPC", RpcTarget.All);
    }
    
    
    [PunRPC]
    private void ShootRPC()
    {
        speed = 1.5f;
        float shootPointX = _animator.GetFloat("Orientation") < 0 ? -1.1f : 1.1f;
        _shootPointPosition = transform.position + new Vector3(shootPointX, 1.4f, 1f);
        _shootDirection = target.transform.position - _shootPointPosition;
        GameObject bullet = Instantiate(projectile, _shootPointPosition, Quaternion.Euler(0, 0, Mathf.Atan2(_shootDirection.y, _shootDirection.x) * Mathf.Rad2Deg));
        bullet.GetComponent<BulletScript>().Damage = this.Damage;
        bullet.GetComponent<Rigidbody2D>().AddForce(_shootDirection.normalized * _projSpeed);
        Destroy(bullet, 3);
    }
    
    
    [PunRPC]
    private void SetTargetRPC(Transform player)
    {
        target = player;
    }
}