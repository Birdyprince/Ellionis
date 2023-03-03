using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
namespace Items.Weapon.Axe
{
    public class Axe_script : WeaponScript

    { 
        public override int Damage { get; protected set; } = 10;
        public override string Name { get; protected set; } = "Axe";
        
        public Transform Weapon; // Référence à l'arme

        public Animator animator;

        private Vector2 _direction;
        private float _hittingspeed = 0.5f;
        private float _hitready = 0;
        private bool _hitting = false;

        private PhotonView _view;
        private PhotonView _gunView;


        void Start()
        {
            _view = transform.root.GetComponent<PhotonView>();
            _gunView = transform.GetComponent<PhotonView>();
            
        }

        void Update()
        {
            if (_view.IsMine)
            {

                if (Input.GetMouseButtonDown(0)) _hitting = true;
                if (Input.GetMouseButtonUp(0)) _hitting = false;

                if (_hitting)
                {
                    if (Time.time > _hitready)
                    {
                        _hitready =
                            Time.time + 1 / _hittingspeed; // Set _shotReady pour calculer le firerate au prochain appel

                        _gunView.RPC("slice", RpcTarget.All);
                        animator.SetTrigger("sclicing"); // Animation de recule
                    }
                }
            }
        }

        private void OnDisable()
        {
            _hitting = false;
        }
    
    }
    
    
}
