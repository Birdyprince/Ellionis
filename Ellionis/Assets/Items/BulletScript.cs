using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public int Damage { get; set; }
    private Rigidbody2D _rb;
    private bool _isMoving;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!_isMoving && _rb.velocity.magnitude > 0) _isMoving = true;
        if (_isMoving && _rb.velocity.magnitude < 2) Destroy(gameObject);
    }
}
