using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class PlayerController : MonoBehaviour
    {
        // PUBLIC ATTRIBUTES
        public float moveSpeed = 5f;
        public Rigidbody2D rb2d;
        public Animator animator;

        // PRIVATE ATTRIBUTES
        private Vector2 _movement;
        private Vector3 _mousePosition;

        void Start()
        {
        }

        void Update()
        {
            // INPUT HANDLER FOR MOVEMENT
            _movement.x = Input.GetAxisRaw("Horizontal");
            _movement.y = Input.GetAxisRaw("Vertical");
            _movement = _movement.normalized;

            // MOUSE POSITION HANDLER FOR ANIMATION
            _mousePosition = Input.mousePosition;
            _mousePosition.x -= Screen.width / 2;
            _mousePosition.y -= Screen.height / 2;
            _mousePosition = _mousePosition.normalized;
            animator.SetFloat("Horizontal", _mousePosition.x);
            animator.SetFloat("Vertical", _mousePosition.y);
            animator.SetFloat("Speed", _movement.magnitude);
        }

        void FixedUpdate()
        {
            // MOVEMENT UPDATE
            rb2d.MovePosition(rb2d.position + _movement * moveSpeed * Time.fixedDeltaTime);
        }
    }
}
