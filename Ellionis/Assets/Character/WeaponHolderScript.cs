using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class WeaponHolderScript : MonoBehaviour
    {
        // PUBLIC ATTRIBUTES
        public Transform gun;

        // PRIVATE ATTRIBUTES
        private Vector2 _direction;
        
        void Start()
        {

        }
        
        void Update()
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            _direction = mousePos - (Vector2)gun.position;
        }

        private void FixedUpdate()
        {
            FaceMouse();
        }

        void FaceMouse()
        {
            gun.transform.right = _direction;
        }
    }
}
