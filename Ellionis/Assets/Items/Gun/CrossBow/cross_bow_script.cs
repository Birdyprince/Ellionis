using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;


namespace Items.Gun.Bow
{
    public class cross_bow_script : GunScript
    {

        public override int Damage { get; protected set; } = 25;
        public override string Name { get; protected set; } = "CrossBow";

        public Transform Gun; // Référence à l'arme
        public GameObject bullet; // Référence à son projectile
        private AudioSource _audioSource;

        public Animator animator;

        private Vector2 _direction;
        private Transform _shootPoint; // Spawn point des projectiles

        public readonly int MaxAmmo = -1;
        [NonSerialized] public int ammo = -1;
        private float _bulletSpeed = 1000;
        private float _fireRate = 1f;
        private float _shotReady = 0;
        private bool _shooting = false;

        private HudScript HUD;
        private SpriteRenderer _sr;
        
        private PhotonView _view;
        private PhotonView _gunView;


        void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            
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
                Vector2 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
                _direction = mousePos - (Vector2)_shootPoint.position;

                if (Input.GetMouseButtonDown(0)) _shooting = true;
                if (Input.GetMouseButtonUp(0)) _shooting = false;

                if (_shooting)
                {
                    if (Time.time > _shotReady)
                    {
                        _shotReady =
                            Time.time + 1 / _fireRate; // Set _shotReady pour calculer le firerate au prochain appel

                       //  _gunView.RPC("BulletShoot", RpcTarget.All);
                        animator.SetTrigger("Shoot"); // Animation de recule
                    }
                }
                
                HUD.UpdateAmmo(ammo, MaxAmmo);
            }
        }

        private void OnDisable()
        {
            _shooting = false;
        }

        private void OnEnable()
        {
            if (HUD is not null)
            {
                HUD.UpdateWeaponSprite(_sr.sprite);
            }
        }
        
        
        
        
        [PunRPC]
        public void BulletShoot()
        {
            _audioSource.Play();
            GameObject newBullet = Instantiate(bullet, _shootPoint.position, _shootPoint.rotation);
            newBullet.GetComponent<BulletScript>().Damage = this.Damage;
            newBullet.GetComponent<Rigidbody2D>().AddForce(newBullet.transform.right * _bulletSpeed);
            Destroy(newBullet, 3f);
        }
    }
}
