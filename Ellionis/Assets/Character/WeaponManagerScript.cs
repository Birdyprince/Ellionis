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
        public GameObject MagicWand;
        public GameObject Axe;
        public GameObject Banana;

        /////////////////////////////////////////////////////////////
        
        
        public List<GameObject> weapons = new List<GameObject>();   // Liste des armes du joueur
        public GameObject currentWeapon;                            // Arme portée par le joueur
        public int currentWeaponIndex;                              // Index de l'arme portée par le joueur
        public GameObject weaponHolder;                             // Référence au weaponHolder
        public WeaponHolderScript holderScript;                     // Référence au script du weaponHolder

        public PhotonView view;
        
        private HudScript HUD;

        private void Awake()
        {
            HUD = transform.root.Find("Camera").Find("HUD").GetComponent<HudScript>();
        }

        void Start()
        {
            view = transform.root.GetComponent<PhotonView>();

            if (view.IsMine)
            {
                InitWeapons();
                AddWeapon(None);
            }
        }

        private void Update()
        {
            if (view.IsMine)
            {
                if (Input.GetKeyDown(KeyCode.G))
                {
                    AddWeapon(SmallGun);
                    AddWeapon(AssaultRifle);
                    AddWeapon(Bow);
                    AddWeapon(MagicWand);
                    AddWeapon(Axe);
                    AddWeapon(Banana);
                }

                if (Input.GetKeyDown(KeyCode.F))
                {
                    NextWeapon();
                }
            }
        }

        
        
        
        public void AddWeapon(GameObject weapon)
        {
            if (weapon.name == None.name) view.RPC("AddNone", RpcTarget.AllBuffered);
            if (weapon.name == SmallGun.name) view.RPC("AddSmallGun", RpcTarget.AllBuffered);
            if (weapon.name == AssaultRifle.name) view.RPC("AddAssaultRifle", RpcTarget.AllBuffered);
            if (weapon.name == Bow.name) view.RPC("AddBow", RpcTarget.AllBuffered);
            if (weapon.name == MagicWand.name) view.RPC("AddMagicWand", RpcTarget.AllBuffered);
            if (weapon.name == Axe.name) view.RPC("AddAxe", RpcTarget.AllBuffered);
            if (weapon.name == Banana.name) view.RPC("AddBanana", RpcTarget.AllBuffered);
        }
        
        [PunRPC] public void AddNone() { weapons.Add(None); }
        [PunRPC] public void AddSmallGun() { weapons.Add(SmallGun); }
        [PunRPC] public void AddAssaultRifle() { weapons.Add(AssaultRifle); }
        [PunRPC] public void AddBow() { weapons.Add(Bow); }
        [PunRPC] public void AddMagicWand() { weapons.Add(MagicWand); }
        [PunRPC] public void AddAxe() { weapons.Add(Axe); }
        [PunRPC] public void AddBanana() { weapons.Add(Banana); }




        public void NextWeapon()
        {
            if (HUD is not null) HUD.Reload(false);
            currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Count;
            view.RPC("SetActiveWeapon", RpcTarget.AllBuffered, currentWeaponIndex);
        }

        [PunRPC]
        public void SetActiveWeapon(int index)
        {
            foreach (GameObject weapon in weapons) weapon.SetActive(false);
            currentWeapon = weapons[index];
            currentWeapon.gameObject.SetActive(true);
        }
        
        
        
        
        private void InitWeapons() { view.RPC("SetAllWeaponsFalse", RpcTarget.AllBuffered); }
        
        [PunRPC]
        private void SetAllWeaponsFalse()
        {
            SmallGun.SetActive(false);
            AssaultRifle.SetActive(false);
            Bow.SetActive(false);
            MagicWand.SetActive(false);
            Axe.SetActive(false);
            Banana.SetActive(false);
        }



        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // FOR OTHER SCRIPTS ///////////////////////////////////////////////////////////////////////////////////////////


        private GameObject GetWeaponByName(string n = "") { return n switch
        {
            "SmallGun" => SmallGun,
            "AssaultRifle" => AssaultRifle,
            "Bow" => Bow,
            "MagicWand" => MagicWand,
            "Axe" => Axe,
            "Banana" => Banana,
            _ => None,
        }; }
        
        public void AddWeaponByName(string n = "") { AddWeapon(GetWeaponByName(n)); }
        
        public bool IsEquipped(string n = "") { return weapons.Contains(GetWeaponByName(n)); }
    }
}
