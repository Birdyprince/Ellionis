using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 5f;
        public Rigidbody2D rb2d;
        public Animator animator;
        
        private Vector2 _movement;
        private Vector3 _mousePosition;
        
        
        void Update()
        {
            // Input -> Movement
            _movement.x = Input.GetAxisRaw("Horizontal");
            _movement.y = Input.GetAxisRaw("Vertical");
            _movement = _movement.normalized;

            // Mouse Position -> Animation
            _mousePosition = Input.mousePosition;
            CenterMouse(ref _mousePosition);
            animator.SetFloat("Horizontal", _mousePosition.x);
            animator.SetFloat("Vertical", _mousePosition.y);
            animator.SetFloat("Speed", _movement.magnitude);
        }

        
        void FixedUpdate()
        {
            UpdateMovement();
        }

        
        void UpdateMovement()
        {
            rb2d.MovePosition(rb2d.position + _movement * moveSpeed * Time.fixedDeltaTime);
        }
        
        
        // Center and normalize the cursor
        void CenterMouse(ref Vector3 mp)
        {
            mp.x -= Screen.width / 2;
            mp.y -= Screen.height / 2;
            mp = mp.normalized;
        }
    }
}
