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

        private bool _isPositiveScale;

        void Start()
        {
        }

        void Update()
        {
            UpdateAimRotation(); // Updates _angle
            
            if (weaponHolder.transform.childCount > 0)
            {
                // Set _weapon
                _weapon = weaponHolder.transform.GetChild(0);
                _weaponSprite = _weapon.GetComponent<SpriteRenderer>();
                
                // Update Sprite
                _isPositiveScale = _weapon.transform.localScale.x > 0;
                UpdateSprite(ref _weapon);
            }
        }
        
        private void FixedUpdate()
        {
            aimRotation.transform.eulerAngles = new Vector3(0, 0, _angle); // Apply rotation
        }

        
        
        
        private void UpdateAimRotation()
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
            
            _direction = (mousePos - this.transform.position).normalized;
            _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        }
        
        
        
        
        private void UpdateSprite(ref Transform weapon)
        {
            if (_angle is > 90 or < -90 && _isPositiveScale)
                FlipSprite(ref weapon, false);
            else if (_angle is not (> 90 or < -90) && !_isPositiveScale)
                FlipSprite(ref weapon, true);
        }
        
        public void FlipSprite(ref Transform weapon, bool positiveScale)
        {
            if (positiveScale)
            {
                var weaponTransform = weapon.transform;
                weaponTransform.localScale = new Vector3(1,1,1);
                weaponTransform.localRotation = Quaternion.Euler(0,0,315);
            }
            else
            {
                var weaponTransform = weapon.transform;
                weaponTransform.localScale = new Vector3(-1,1,1);
                weaponTransform.localRotation = Quaternion.Euler(0,0,225);
            }
        }
    }
}
