using System;
using System.Collections;
using System.Collections.Generic;
using Items.Gun.LittleGun;
using Photon.Pun;
using UnityEngine;

namespace Character
{
    public class WeaponHolderScript : MonoBehaviour
    {
        /*
         *  CharacterObject Scripts :
         *
         *  CharacterCore : Pour les attributs / méthodes basiques de fonctionnement du jeu et des
         *                  interactions qui concernent le personnage, type TakeDamage(), Heal() etc.
         *
         *  PlayerController : Pour gérer les inputs, et tout ce qui concerne la physique du joueur.
         *
         *  WeaponHolderScript : Script de l'objet fils Weapon Holder qui permet de gerer le prefab de type
         *                       Weapon attaché joueur (tenir une arme)
         *
         *  WeaponManagerScript : Script permettant de gérer les armes que possède le joueur.
         */
        
        
        public GameObject weaponHolder;          // Objet fils de aimRotation
        public GameObject aimRotation;           // Objet fils de CharacterObject
        
        private Vector2 _direction;
        private float _angle;

        private bool _isPositiveScale;          // Permet de ne pas appliquer FlipHolder() à chaque frame

        private PhotonView _view;

        void Start()
        {
            _view = transform.root.GetComponent<PhotonView>();
        }

        void Update()
        {
            if (_view.IsMine)
            {
                UpdateAimRotation(); // Updates _angle en fonction de la souris
                _isPositiveScale = weaponHolder.transform.localScale.x > 0; // Récupère la rotation de l'arme pour UpdateFlip()
                var whTransform = weaponHolder.transform;
                UpdateFlip(ref whTransform); // Retourne l'arme si elle est à gauche
            }
        }
        
        private void FixedUpdate()
        {
            aimRotation.transform.eulerAngles = new Vector3(0, 0, _angle);  // Applique la rotation à aimRotation
        }
        
        
        
        
        public void SetWeaponPosition(GameObject weapon) // Change la position de l'arme en fonction de son type
        { 
            aimRotation.transform.localPosition = weapon.CompareTag("Gun") ? new Vector3(0, 0, 0) : new Vector3(0, -0.2f, 0);
        } // Est appelé dans WeaponManagerScript à chaque changement d'arme
        
        
        private void UpdateAimRotation() // Calcule la rotation de l'arme en fonction du curseur
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition); // Récupère la position de la souris
            
            _direction = (mousePos - this.transform.position).normalized;            // Calcule la direction par rapport au joueur
            _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;        // Formule pour calculer l'angle
        }
        
        
        private void UpdateFlip(ref Transform weapon)
        {
            /*
             *  Méthode pour appliquer une symétrie à l'objet WeaponHolder, ce qui permet
             *  à l'arme tenu par le joueur d'être toujours à l'endroit.
             *  UpdateFlip() analyse si le joueur s'est retourné
             *  FlipHolder() qui applique la transformation
             */
            
            if (_angle is > 90 or < -90 && _isPositiveScale)
                FlipHolder(ref weapon, false);
            else if (_angle is not (> 90 or < -90) && !_isPositiveScale)
                FlipHolder(ref weapon, true);
        }
        
        public void FlipHolder(ref Transform wh, bool positiveScale)
        {
            if (positiveScale)
            {
                var holderTransform = wh.transform;
                holderTransform.localScale = new Vector3(1,1,1);
                holderTransform.localRotation = Quaternion.Euler(0,0,315);
            }
            else
            {
                var holderTransform = wh.transform;
                holderTransform.localScale = new Vector3(-1,1,1);
                holderTransform.localRotation = Quaternion.Euler(0,0,225);
            }
        }
    }
}
