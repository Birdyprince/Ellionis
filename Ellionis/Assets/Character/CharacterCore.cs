using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class CharacterCore : MonoBehaviour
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
        
        public int Health { get; set; } = 5;
        public int Armor { get; set; } = 0;
        public PlayerController pc;
        
        private HudScript HUD;

        private void Awake()
        {
            HUD = transform.Find("Camera").Find("HUD").GetComponent<HudScript>();
        }

        void Update()
        {
            HUD.UpdateHealth(Health);
            HUD.UpdateArmor(Armor);
            
            if (Input.GetKeyDown(KeyCode.DownArrow)) TakeDamage();
            if (Input.GetKeyDown(KeyCode.LeftArrow)) Heal();
            if (Input.GetKeyDown(KeyCode.RightArrow)) AddArmor();
        }




        public void TakeDamage(int damage = 1)
        {
            if (damage < 1) return;
            if (Armor > 0) Armor = Armor - damage < 0 ? 0 : Armor - damage;
            else Health = Health - damage < 0 ? 0 : Health - damage;
            HUD.UpdateHealth(Health);
            HUD.UpdateArmor(Armor);
            if (Health <= 0)
            {
                GetComponent<PlayerController>().animator.SetBool("IsAlive",false); //demandé à Yonix
                GetComponent<PlayerController>().rb2d.bodyType = RigidbodyType2D.Static;
            }
        }
        
        public void DamageHealth(int damage = 1)
        {
            if (damage < 1) return;
            Health = Health - damage < 0 ? 0 : Health - damage;
            HUD.UpdateHealth(Health);
        }
        
        public void DamageArmor(int damage = 1)
        {
            if (damage < 1) return;
            Armor = Armor - damage < 0 ? 0 : Armor - damage;
            HUD.UpdateArmor(Armor);
        }

        public void Heal(int health = 1)
        {
            if (health < 1) return;
            Health = Health + health > 5 ? 5 : Health + health;
            HUD.UpdateHealth(Health);
        }

        public void AddArmor(int armor = 1)
        {
            if (armor < 1) return;
            Armor = Armor + armor > 5 ? 5 : Armor + armor;
            HUD.UpdateArmor(Armor);
        }
    }
}