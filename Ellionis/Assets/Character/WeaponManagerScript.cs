using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Character
{
    public class WeaponManagerScript : MonoBehaviour
    {
        //// WEAPONS ////

        public GameObject TestGun;
        public GameObject TestRiffle;

        /////////////////
        
        public List<GameObject> weapons = new List<GameObject>();
        public GameObject currentWeapon;
        public int currentWeaponIndex;
        public GameObject weaponHolder;

        private WeaponHolderScript _holderScript;
        
        void Start()
        {
            _holderScript = weaponHolder.GetComponent<WeaponHolderScript>();
            
            if (weapons.Count == 0) // Base weapon
            {
                GameObject newWeapon = Instantiate(TestGun, weaponHolder.transform);
                currentWeapon = newWeapon;
                weapons.Add(newWeapon);
            }
        }
        
        void Update()
        {
        }




        private void ChangeWeapon(int index)
        {
            if (weapons.Count == 1) return;
            
            currentWeapon.SetActive(false);

            GameObject newWeapon = weapons[index];

            newWeapon.transform.SetSiblingIndex(0);
            newWeapon.SetActive(true);
            
            currentWeapon = newWeapon;
            currentWeaponIndex = index;
        }
    }
}
