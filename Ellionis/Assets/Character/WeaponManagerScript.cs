using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;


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

        public GameObject None;
        public GameObject SmallGun;
        public GameObject AssaultRifle;
        public GameObject Bow;
        public GameObject Axe; 

        /////////////////////////////////////////////////////////////
        
        
        public List<GameObject> weapons = new List<GameObject>();   // Liste des armes du joueur
        public GameObject currentWeapon;                            // Arme portée par le joueur
        public int currentWeaponIndex;                              // Index de l'arme portée par le joueur
        public GameObject weaponHolder;                             // Référence au weaponHolder
        public WeaponHolderScript holderScript;                     // Référence au script du weaponHolder

        private PhotonView _view;

        void Start()
        {
            _view = transform.root.GetComponent<PhotonView>();

            if (_view.IsMine)
            {
                AddWeapon(None);
                InitWeapons();
            }
        }

        private void Update()
        {
            if (_view.IsMine)
            {
                // Debug.Log(currentWeaponIndex);
                
                if (Input.GetKeyDown(KeyCode.T))
                {
                    foreach (GameObject weapon in weapons) Debug.Log(weapon.name);
                }
                
                if (Input.GetKeyDown(KeyCode.R))
                {
                    AddWeapon(SmallGun);
                    //AddWeapon(AssaultRifle);
                    AddWeapon(Bow);
                }

                if (Input.GetKeyDown(KeyCode.F))
                {
                    NextWeapon();
                }
            }
        }

        
        
        
        public void AddWeapon(GameObject weapon)
        {
            if (weapon.name == None.name) _view.RPC("AddNone", RpcTarget.AllBuffered);
            if (weapon.name == SmallGun.name) _view.RPC("AddSmallGun", RpcTarget.AllBuffered);
            if (weapon.name == AssaultRifle.name) _view.RPC("AddAssaultRifle", RpcTarget.AllBuffered);
            if (weapon.name == AssaultRifle.name) _view.RPC("Bow", RpcTarget.AllBuffered);
            if (weapon.name == AssaultRifle.name) _view.RPC("Axe", RpcTarget.AllBuffered);
        }
        
        [PunRPC] public void AddNone() { weapons.Add(None); }
        [PunRPC] public void AddSmallGun() { weapons.Add(SmallGun); }
        [PunRPC] public void AddAssaultRifle() { weapons.Add(AssaultRifle); }
        [PunRPC] public void AddBow() { weapons.Add(Bow); }
        [PunRPC] public void AddAxe() { weapons.Add(Axe); }




        public void NextWeapon()
        {
            currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Count;
            _view.RPC("SetActiveWeapon", RpcTarget.AllBuffered, currentWeaponIndex);
        }

        [PunRPC]
        public void SetActiveWeapon(int index)
        {
            foreach (GameObject weapon in weapons) weapon.SetActive(false);
            currentWeapon = weapons[index];
            currentWeapon.gameObject.SetActive(true);
        }
        
        
        
        
        private void InitWeapons() { _view.RPC("SetAllWeaponsInactive", RpcTarget.AllBuffered); }
        
        [PunRPC]
        private void SetAllWeaponsFalse()
        {
            SmallGun.SetActive(false);
            AssaultRifle.SetActive(false);
            Bow.SetActive(false);
            Axe.SetActive(false);
        }
    }
}
