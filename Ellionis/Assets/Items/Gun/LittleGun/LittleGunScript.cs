using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Pun.Demo.Asteroids;
using TMPro;


namespace Items.Gun.LittleGun
{
    public class LittleGunScript : GunScript
    {
        public override int Damage { get; protected set; } = 5;
        public override string Name { get; protected set; } = "Little Gun";

        public Transform Gun;           // Référence à l'arme
        public GameObject bullet;       // Référence à son projectile
        
        private AudioSource _audioSource;
        private AudioSource _reload1;
        private AudioSource _reload2;

        public Animator animator;

        private Vector2 _direction;
        private Transform _shootPoint;  // Spawn point des projectiles

        public readonly int MaxAmmo = 9;
        [NonSerialized] public int ammo = 9;
        private bool _reloading = false;
        private float _bulletSpeed = 600f; 
        private float _fireRate = 1.75f;
        private float _shotReady = 0;
        private bool _shooting = false;

        private HudScript HUD;
        private SpriteRenderer _sr;
        
        private PhotonView _view;
        private PhotonView _gunView;
        
        void Awake()
        {
            var root = transform.root;
            
            _audioSource = GetComponent<AudioSource>();
            _reload1 = root.Find("Reload1SFX").GetComponent<AudioSource>();
            _reload2 = root.Find("Reload2SFX").GetComponent<AudioSource>();
            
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

                
                // ACTION : SHOOT
                if (Input.GetMouseButtonDown(0)) _shooting = true;
                if (Input.GetMouseButtonUp(0)) _shooting = false;
                if (_shooting && !_reloading && ammo > 0)
                {
                    if (Time.time > _shotReady)
                    {
                        _shotReady = Time.time + 1 / _fireRate;         // Set _shotReady pour calculer le firerate au prochain appel

                        ammo--;
                   //      _gunView.RPC("BulletShoot", RpcTarget.All);
                        animator.SetTrigger("Shoot");                   // Animation de recule
                    }
                }

                
                // ACTION : RELOAD
                if (Input.GetKeyDown(KeyCode.R) && !_reloading)
                {
                    _reloading = true;
                    HUD.Reload(true);
                    _reload1.Play();
                    StartCoroutine(Reload());
                }
                
                HUD.UpdateAmmo(ammo, MaxAmmo);
            }
        }

        private void OnDisable()
        {
            _shooting = false;
            _reloading = false;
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




        IEnumerator Reload()
        {
            yield return new WaitForSeconds(.9f);     // Temps de rechargement
            _reload2.Play();
            ammo = MaxAmmo;
            _reloading = false;
            HUD.Reload(false);
        }
    }
}
