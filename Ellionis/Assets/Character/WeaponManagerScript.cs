using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Character
{
    public class WeaponManagerScript : MonoBehaviour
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
        
        
        //// WEAPONS //// (Toutes les armes doivent être référencées)

        public GameObject LittleGun;
        public GameObject AssaultRifle;

        /////////////////////////////////////////////////////////////
        
        
        public List<GameObject> weapons = new List<GameObject>();   // Liste des armes du joueur
        public GameObject currentWeapon;                            // Arme portée par le joueur
        public int currentWeaponIndex;                              // Index de l'arme portée par le joueur
        public GameObject weaponHolder;                             // Référence au weaponHolder
        public WeaponHolderScript holderScript;                     // Référence au script du weaponHolder
        
        void Start()
        {
            AssaultRifle.SetActive(false);
            
            AddWeapon(LittleGun, false);    // Équipe l'arme de base au joueur
            currentWeapon = LittleGun;
            currentWeaponIndex = 0;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                AddWeapon(AssaultRifle, false);
                Debug.Log("Add");
            }

            if (Input.GetKeyDown(KeyCode.F))
            {
                ChangeWeapon((currentWeaponIndex + 1) % weapons.Count);
                Debug.Log("Change");
            }
        }


        
        
        private void AddWeapon(GameObject weapon, bool equip = true) // Ajoute une arme au joueur
        {
            weapons.Add(weapon);

            if (equip)
                ChangeWeapon(weapons.Count - 1);
        }
        
        
        
        
        private void ChangeWeapon(int index) // Change d'arme avec celle d'indice i
        {
            if (weapons.Count == 1) return;                 // Annule si qu'une seule arme
            
            currentWeapon.SetActive(false);                 // Ancienne arme désactvée (se retire)

            GameObject weaponToAdd = weapons[index];        // Récupère la nouvelle arme

            weaponToAdd.transform.SetSiblingIndex(0);       // La nouvelle arme devient le fils i = 0 de weaponHolder
            weaponToAdd.SetActive(true);                    // La nouvelle arme devient active (apparait)

            currentWeapon = weaponToAdd;
            currentWeaponIndex = index;
            
            holderScript.SetWeaponPosition(currentWeapon);  // Change la position de l'arme en fonction de son type
        }
    }
}
