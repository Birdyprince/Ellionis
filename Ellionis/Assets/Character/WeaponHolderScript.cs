using System;
using System.Collections;
using System.Collections.Generic;
using Items.Gun.LittleGun;
using Photon.Pun;
using UnityEngine;

namespace Character
{
    public class WeaponHolderScript : MonoBehaviour, IPunObservable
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
        
        // POUR LA ROTATION DE L'ARME
        private Vector2 _direction;
        private float _angle;
        private Quaternion _aimRotation;

        // POUR LE SENS DE L'ARME
        private bool _isPositiveScale;
        private Vector3 _holderScale;
        private Quaternion _holderRotation;
        
        private PhotonView _view;

        void Start()
        {
            _view = transform.GetComponent<PhotonView>();
        }

        void Update()
        {
            if (_view.IsMine) _isPositiveScale = weaponHolder.transform.localScale.x > 0;
        }
        
        private void FixedUpdate()
        {
            if (_view.IsMine)
            {
                UpdateAimRotation();
                UpdateFlip();
            }
        }

        // VOIR CHATGPT INFOS
        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
        {
            if (stream.IsWriting)
            {
                stream.SendNext(_aimRotation);
                stream.SendNext(_holderRotation);
                stream.SendNext(_holderScale);
            }
            else
            {
                _aimRotation = (Quaternion)stream.ReceiveNext();
                _holderRotation = (Quaternion)stream.ReceiveNext();
                _holderScale = (Vector3)stream.ReceiveNext();
                
                aimRotation.transform.localRotation = Quaternion.Lerp(aimRotation.transform.localRotation, _aimRotation, Time.deltaTime * 10f);
                weaponHolder.transform.localRotation = _holderRotation;
                weaponHolder.transform.localScale = _holderScale;
            }
        }
        
        
        
        
        // - - - ROTATION - - -
        private void UpdateAimRotation() // Procédure qui met à jour la rotation de aimRotation
        {
            Vector3 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition); // Récupère la position de la souris
            _direction = (mousePos - transform.position).normalized;                 // Calcule la direction par rapport au joueur
            _angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;        // Formule pour calculer l'angle
            _aimRotation = Quaternion.Euler(0, 0, _angle);                           // Update l'attribut _rotation
            aimRotation.transform.localRotation = _aimRotation;                      // Applique la rotation
        }
        // - - - - - - - - - - -
        
        
        
        
        // - - - - FLIP - - - -
        private void UpdateFlip()
        {
            if (_angle is > 90 or < -90 && _isPositiveScale)
                FlipHolder(false);
            else if (_angle is not (> 90 or < -90) && !_isPositiveScale)
                FlipHolder(true);
        }
        
        private void FlipHolder(bool positiveScale) // Procédure qui met à jour le sens de l'arme
        {
            if (positiveScale)
            {
                _holderRotation = Quaternion.Euler(0, 0, 315);
                _holderScale = new Vector3(1, 1, 1);
                weaponHolder.transform.localRotation = _holderRotation;
                weaponHolder.transform.localScale = _holderScale;
            }
            else
            {
                _holderRotation = Quaternion.Euler(0, 0, 225);
                _holderScale = new Vector3(-1, 1, 1);
                weaponHolder.transform.localRotation = _holderRotation;
                weaponHolder.transform.localScale = _holderScale;
            }
        }
        // - - - - - - - - - - -
        
        
                
        
        public void SetWeaponPosition(GameObject weapon) // Change la position de l'arme en fonction de son type
        { 
            aimRotation.transform.localPosition = weapon.CompareTag("Gun") 
                ? new Vector3(0, 0, 0) : new Vector3(0, -0.2f, 0);
        }
    }
}
