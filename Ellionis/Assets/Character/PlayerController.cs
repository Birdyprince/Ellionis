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
        private bool canDash = true;
        private bool isDashing = false;
        private float dashingPower = 20f; 
        private float dashingTime = 0.1f;
        private float dashingCooldown = 1f;
        public float moveSpeed = 5f;
        public Rigidbody2D rb2d;
        public Animator animator;
        
        [SerializeField] public Camera cam;
        
        [NonSerialized] public Vector2 movement;
        private Vector3 _mousePosition;
        // condition de dash skill point 
        private CharacterCore characterCore;
        
        private PhotonView _view;
        private HudScript HUD;
        
        private ParticleSystem _dashParticles;
        private AudioSource _dashSFX;
        
        private void Awake()
        {
            HUD = transform.root.Find("Camera").Find("HUD").GetComponent<HudScript>();
            _dashParticles = transform.Find("DashEffect").GetComponent<ParticleSystem>();
            _dashSFX = transform.Find("DashEffect").GetComponent<AudioSource>();
            characterCore = GetComponent<CharacterCore>();
        }
        
        private void Start()
        {
            _view = GetComponent<PhotonView>();

            if (!_view.IsMine)
            {
                cam.enabled = false;
                cam.transform.Find("HUD").GetComponent<Canvas>().enabled = false;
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
                HUD.UpdateDashText(canDash);
                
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
                if (rb2d.bodyType != RigidbodyType2D.Static)
                    UpdateMovement();
            }
        }
        
        
        void MovementInput()
        {
            // Input -> Movement
            movement.x = Input.GetAxisRaw("Horizontal"); // gère les inputs droite et gauche
            movement.y = Input.GetAxisRaw("Vertical"); // gère les inputs haut et bas
            movement = movement.normalized; // gère la vitesse en diagonale

            // Mouse Position -> Animation
            _mousePosition = Input.mousePosition; // récupère la position de la souris
            CenterMouse(ref _mousePosition); // fonction aux qui centre les coordonnées
            animator.SetFloat("Horizontal", _mousePosition.x); // envoie les coordonnées à l'animator
            animator.SetFloat("Vertical", _mousePosition.y);
            animator.SetFloat("Speed", movement.magnitude);
            // L'animator tourne automatiquement le personnage selon les coordonées
        }
        
        void UpdateMovement()
        {
            if (rb2d.bodyType != RigidbodyType2D.Static)
                rb2d.MovePosition(rb2d.position + movement * moveSpeed * Time.fixedDeltaTime);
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
            if (characterCore.canuseDash() || true)
            {
                canDash = false;
                isDashing = true;
                
                if (_dashParticles is not null) _dashParticles.Play();
                if (_dashSFX is not null) _dashSFX.Play();
                
                //Vector2 dashDirection = _mousePosition .normalized;     //- transform.position si besoin 
                Vector2 dashDirection = movement.normalized;
                rb2d.velocity = dashDirection * dashingPower;
                dashEndTime = Time.time + dashingTime;

                yield return new WaitForSeconds(dashingTime);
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
