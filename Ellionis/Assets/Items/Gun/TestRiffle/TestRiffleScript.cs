using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Items.Gun.TestRiffle
{
    public class TestRiffleScript : GunScript
    {
        public override int Damage { get; protected set; } = 10;
        public override string Name { get; protected set; } = "TestGun";
        
        void Start()
        {

        }
        
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse0)) Debug.Log("Riffle Shoot");
        }
    }
}
