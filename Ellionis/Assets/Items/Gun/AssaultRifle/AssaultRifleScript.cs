using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

namespace Items.Gun.AssaultRifle
{
    public class AssaultRifleScript : GunScript
    {
        public override int Damage { get; protected set; } = 10;
        public override string Name { get; protected set; } = "Assault Rifle";

        public Transform Gun;           // Référence à l'arme
        public GameObject bullet;       // Référence à son projectile

        public Animator animator;

        private Vector2 _direction;
        private Transform _shootPoint;  // Spawn point des projectiles

        private float _bulletSpeed = 900f; 
        private float _fireRate = 5f;
        private float _shotReady = 0;
        private bool _shooting = false;

        private PhotonView _view;
        private PhotonView _gunView;
        
        void Start()
        {
            _view = transform.root.GetComponent<PhotonView>();
            _gunView = transform.GetComponent<PhotonView>();
            
            _shootPoint = transform.parent.transform.parent.Find("ShootPoint"); // Récupère l'objet fils ShootPoint
        }
        
        void Update()
        {
            if (_view.IsMine)
            {
                Vector2 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
                _direction = mousePos - (Vector2)_shootPoint.position;

                if (Input.GetMouseButtonDown(0)) _shooting = true;
                if (Input.GetMouseButtonUp(0)) _shooting = false;

                if (_shooting)
                {
                    if (Time.time > _shotReady)
                    {
                        _shotReady = Time.time + 1 / _fireRate;                     // Set _shotReady pour calculer le firerate au prochain appel

                        _gunView.RPC("BulletShoot", RpcTarget.All);
                        animator.SetTrigger("Shoot");                            // Animation de recule
                    }
                }
            }
        }

        private void OnDisable()
        {
            _shooting = false;
        }

        
        

        [PunRPC]
        public void BulletShoot()
        {
            GameObject newBullet = Instantiate(bullet, _shootPoint.position, _shootPoint.rotation);
            newBullet.GetComponent<Rigidbody2D>().AddForce(newBullet.transform.right * _bulletSpeed);
            Destroy(newBullet, 3f);
        }
    }
}
