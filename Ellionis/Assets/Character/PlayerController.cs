using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

namespace Character
{
    public class PlayerController : MonoBehaviour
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
        private float dashEndTime;
        private float horizontal;
        [SerializeField] private TrailRenderer tr;
        private bool canDash = true;
        private bool isDashing = false;
        private float dashingPower = 20f; 
        private float dashingTime = 0.1f;
        private float dashingCooldown = 0.5f;
        public float moveSpeed = 5f;
        public Rigidbody2D rb2d;
        public Animator animator;
        
        [SerializeField] public Camera cam;
        
        private Vector2 _movement;
        private Vector3 _mousePosition;
// condition de dash skill point 
        private CharacterCore characterCore;
        
        private PhotonView _view;

        private void Start()
        {
            characterCore = GetComponent<CharacterCore>();
            _view = GetComponent<PhotonView>();

            if (!_view.IsMine)
            {
                cam.enabled = false;
            }
        }
        
        
        
        public void PlayerSkills_OnSkillsUnlocked(object sender, PlayerSkills.OnSkillUnlockedEventArgs e)
        {
            switch (e.SkillType)
            {
                
                case PlayerSkills.SkillType.MoveSpeed_1:
                    Debug.Log("movespeed1");
                    moveSpeed += 2;
                    break;
            }
            switch (e.SkillType)
            {
                case PlayerSkills.SkillType.MoveSpeed_2:
                    moveSpeed += 2;
                    break;
            }
            // etc pour la vie ou pour les autres trucs 
        }
        

        void Update()
        {
            horizontal = Input.GetAxisRaw("Horizontal");
            
            if (_view.IsMine)
            {
                MovementInput(); // Récupère les input pour update la position du personnage

                if (isDashing) return;

                if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
                {
                    StartCoroutine(Dash());
                }
            }
        }
        
        
        void FixedUpdate()
        {
            if (isDashing)
            {
                if (Time.time >= dashEndTime)
                    isDashing = false;
                else
                    rb2d.velocity = rb2d.velocity.normalized * dashingPower;
            }
            else
            {
                UpdateMovement();
            }
        }
        void MovementInput()
        {
            // Input -> Movement
            _movement.x = Input.GetAxisRaw("Horizontal"); // gère les inputs droite et gauche
            _movement.y = Input.GetAxisRaw("Vertical"); // gère les inputs haut et bas
            _movement = _movement.normalized; // gère la vitesse en diagonale

            // Mouse Position -> Animation
            _mousePosition = Input.mousePosition; // récupère la position de la souris
            CenterMouse(ref _mousePosition); // fonction aux qui centre les coordonnées
            animator.SetFloat("Horizontal", _mousePosition.x); // envoie les coordonnées à l'animator
            animator.SetFloat("Vertical", _mousePosition.y);
            animator.SetFloat("Speed", _movement.magnitude);
            // L'animator tourne automatiquement le personnage selon les coordonées
        }
        
        void UpdateMovement()
        {
            rb2d.MovePosition(rb2d.position + _movement * moveSpeed * Time.fixedDeltaTime);
        }
        
        void CenterMouse(ref Vector3 mp)
        {
            // Centre le curseur de la souris, l'origine de l'écran n'est pas un coin mais le centre
            mp.x -= Screen.width / 2;
            mp.y -= Screen.height / 2;
            mp = mp.normalized;
        }
        
        
        
        private IEnumerator Dash()
        {
            if (characterCore.canuseDash())
            {
                canDash = false;
                isDashing = true;

                //Vector2 dashDirection = _mousePosition .normalized;     //- transform.position si besoin 
                Vector2 dashDirection = _movement.normalized;
                rb2d.velocity = dashDirection * dashingPower;
                dashEndTime = Time.time + dashingTime;
                tr.emitting = true;

                yield return new WaitForSeconds(dashingTime);
                tr.emitting = false;
                isDashing = false;

                yield return new WaitForSeconds(dashingCooldown);
                canDash = true;
            }
            else
            {
                Debug.Log("grr");
            }
        }

    }
    
}
