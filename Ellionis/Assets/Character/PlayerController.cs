using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

        public float moveSpeed = 5f;
        public Rigidbody2D rb2d;
        public Animator animator;
        
        private Vector2 _movement;
        private Vector3 _mousePosition;
        
        
        void Update()
        {
            // Input -> Movement
            _movement.x = Input.GetAxisRaw("Horizontal");   // gère les inputs droite et gauche
            _movement.y = Input.GetAxisRaw("Vertical");     // gère les inputs haut et bas
            _movement = _movement.normalized;               // gère la vitesse en diagonale

            // Mouse Position -> Animation
            _mousePosition = Input.mousePosition;                   // récupère la position de la souris
            CenterMouse(ref _mousePosition);                        // fonction aux qui centre les coordonnées
            animator.SetFloat("Horizontal", _mousePosition.x);      // envoie les coordonnées à l'animator
            animator.SetFloat("Vertical", _mousePosition.y);
            animator.SetFloat("Speed", _movement.magnitude);
            // L'animator tourne automatiquement le personnage selon les coordonées
        }

        
        void FixedUpdate()
        {
            UpdateMovement(); // Bouge le personnage
        }

        
        void UpdateMovement()
        {
            // Applique un mouvement sur le rigidbody
            rb2d.MovePosition(rb2d.position + _movement * moveSpeed * Time.fixedDeltaTime);
        }
        
        
        
        
        // Centre le curseur de la souris, l'origine de l'écran n'est pas un coin mais le centre
        void CenterMouse(ref Vector3 mp)
        {
            mp.x -= Screen.width / 2;
            mp.y -= Screen.height / 2;
            mp = mp.normalized;
        }
    }
}
