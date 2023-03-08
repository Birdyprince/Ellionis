using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public int Damage { get; set; }
    private Rigidbody2D _rb;
    private bool _isMoving;
    private float _oldVelocity;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!_isMoving && _rb.velocity.magnitude > 0)
        {
            _isMoving = true;
            _oldVelocity = _rb.velocity.magnitude;
        }
        if (_isMoving)
        {
            var currentVelocity = _rb.velocity.magnitude;
            if (currentVelocity - _oldVelocity < -1)
                Destroy(gameObject);
            _oldVelocity = _rb.velocity.magnitude;
        }
        // if (_isMoving && _rb.velocity.magnitude < 7) Destroy(gameObject);
    }
}
