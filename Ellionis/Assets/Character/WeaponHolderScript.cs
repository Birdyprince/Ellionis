using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class WeaponHolderScript : MonoBehaviour
    {
        public GameObject weaponHolder;
        public Transform aimRotation;
        
        private Vector2 _direction;
        private float _angle;
        
        private Transform _weapon;
        private SpriteRenderer _weaponSprite;
        
        private bool _doFlipSprite = false; // Only for FlipSprite()


        void Start()
        {
        }


        void Update()
        {
            UpdateAimRotation(); // Updates _angle

            
            // Set _weapon _weaponSprite
            if (weaponHolder.transform.childCount == 1)
            {
                _weapon = weaponHolder.transform.GetChild(0);
                _weaponSprite = _weapon.GetComponent<SpriteRenderer>();
                
                FlipSprite();
            }
        }

        
        private void FixedUpdate()
        {
            aimRotation.transform.eulerAngles = new Vector3(0, 0, _angle); // Apply rotation
        }

        
        void UpdateAimRotation()
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
            _direction = (mousePos - transform.position).normalized;
            _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        }

        
        void FlipSprite()
        {
            if (_angle is > 90 or < -90)
            {
                if (!_doFlipSprite)
                {
                    var weaponTransform = _weapon.transform;
                    Vector3 localScale = weaponTransform.localScale;
                    
                    localScale.x *= -1;
                    weaponTransform.localScale = localScale;
                    _weapon.transform.Rotate(0, 0, -90);

                    _doFlipSprite = true;
                }
            }
            else
            {
                if (_doFlipSprite)
                {
                    var weaponTransform = _weapon.transform;
                    Vector3 localScale = weaponTransform.localScale;
                    
                    localScale.x *= -1;
                    weaponTransform.localScale = localScale;
                    _weapon.transform.Rotate(0, 0, 90);

                    _doFlipSprite = false;
                }
            }
        }
    }
}
