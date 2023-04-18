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
        
        public Transform Axe; // Référence à l'arme
        public GameObject bullet;       // Référence à son projectile

        public Animator animator;

        private Vector2 _direction;
        private Transform _shootPoint;  // Spawn point des projectiles
        
        public readonly int MaxAmmo = -1;
        [NonSerialized] public int ammo = -1;
        
        private float _hittingspeed = 1f;
        private float _hitready = 0;
        private bool _hitting = false;

        private HudScript HUD;
        private SpriteRenderer _sr;
        
        private PhotonView _view;
        private PhotonView _gunView;


        void Awake()
        {
            var root = transform.root;
            
            _view = root.GetComponent<PhotonView>();
            _gunView = transform.GetComponent<PhotonView>();
            
            HUD = root.Find("Camera").Find("HUD").GetComponent<HudScript>();
            _sr = GetComponent<SpriteRenderer>();
            
            _shootPoint = transform.parent.transform.parent.Find("ShootPoint"); // Récupère l'objet fils ShootPoint
        }

        void Update()
        {
            if (_view.IsMine)
            {
                // DIRECTION DE TIR
                Vector2 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
                _direction = mousePos - (Vector2)_shootPoint.position;

                if (Input.GetMouseButtonDown(0)) _hitting = true;
                if (Input.GetMouseButtonUp(0)) _hitting = false;

                if (_hitting)
                {
                    if (Time.time > _hitready)
                    {
                        _hitready = Time.time + 1 / _hittingspeed; // Set _shotReady pour calculer le firerate au prochain appel

                        _gunView.RPC("Slice", RpcTarget.All);
                        animator.SetTrigger("Hit"); // Animation de recule
                    }
                }
            }
        }

        private void OnDisable()
        {
            _hitting = false;
        }

        private void OnEnable()
        {
            if (HUD is not null)
            {
                HUD.UpdateWeaponSprite(_sr.sprite);
            }
        }
        
        [PunRPC]
        public void Slice()
        {
            // _audioSource.Play();
            GameObject newBullet = Instantiate(bullet, _shootPoint.position, _shootPoint.rotation);
            newBullet.GetComponent<BulletScript>().Damage = this.Damage;
            newBullet.GetComponent<Rigidbody2D>().AddForce(newBullet.transform.right * 10f);
            Destroy(newBullet, .2f);
        }
    }
    
    
}
