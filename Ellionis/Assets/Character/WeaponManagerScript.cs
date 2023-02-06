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

        /////////////////////////////////////////////////////////////
        
        
        public List<GameObject> weapons = new List<GameObject>();   // Liste des armes du joueur
        public GameObject currentWeapon;                            // Arme portée par le joueur
        public int currentWeaponIndex;                              // Index de l'arme portée par le joueur
        public GameObject weaponHolder;                             // Référence au weaponHolder

        private WeaponHolderScript _holderScript;                   // Référence au script du weaponHolder
        
        void Start()
        {
            _holderScript = weaponHolder.GetComponent<WeaponHolderScript>(); // Récupère le script
            
            if (weapons.Count == 0) // Équipe l'arme de base au joueur
            {
                AddWeapon(LittleGun, true);
            }
        }
        
        void Update()
        {
        }

        
        
        
        
        private void AddWeapon(GameObject weapon, bool equip = false) // Ajoute une arme au joueur
        {
            GameObject weaponToAdd = Instantiate(weapon, weaponHolder.transform);  // Instantie l'arme
            weapons.Add(weaponToAdd);                                              // Ajoute l'arme à _weapons
            
            // Est-ce que l'arme doit être équipé directement ?
            if (!equip) return; // Si la fonction s'arrête
            
            currentWeapon = weaponToAdd;
            currentWeaponIndex = weapons.Count - 1;
        }
        
        private void ChangeWeapon(int index) // Change d'arme avec celle d'indice i
        {
            if (weapons.Count == 1) return;             // Annule si qu'une seule arme
            
            currentWeapon.SetActive(false);             // Ancienne arme désactvée (se retire)

            GameObject newWeapon = weapons[index];      // Récupère la nouvelle arme

            newWeapon.transform.SetSiblingIndex(0);     // La nouvelle arme devient le fils i = 0 de weaponHolder
            newWeapon.SetActive(true);                  // La nouvelle arme devient active (apparait)

            currentWeapon = newWeapon;
            currentWeaponIndex = index;
        }
    }
}
