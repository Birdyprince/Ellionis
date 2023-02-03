using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Character
{
    public class WeaponManagerScript : MonoBehaviour
    {
        //// WEAPONS ////

        public GameObject TestGun;

        /////////////////
        
        public int currentWeaponIndex;
        public List<GameObject> weapons = new List<GameObject>();
        public GameObject currentWeapon;
        public GameObject weaponHolder;
        
        void Start()
        {
            if (!weapons.Contains(TestGun))
            {
                GameObject newWeapon = Instantiate(TestGun, weaponHolder.transform);
                currentWeapon = newWeapon;
            }
        }
        
        void Update()
        {
            
        }
    }
}
