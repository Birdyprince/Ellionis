using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Items.Gun.LittleGun
{
    public class LittleGunScript : GunScript
    {
        public override int Damage { get; protected set; } = 10;
        public override string Name { get; protected set; } = "Little Gun";

        public Transform Gun;
        public GameObject bullet;

        private Vector2 _direction;
        private Transform _shootPoint;

        private float _fireRate = 3f;
        private float _shotReady;


        void Start()
        {
            _shootPoint = transform.parent.transform.parent.Find("ShootPoint");
        }
        
        void Update()
        {
            Vector2 mousePos = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
            _direction = mousePos - (Vector2)_shootPoint.position;

            if (Input.GetMouseButtonDown(0))
            {
                if (Time.time > _shotReady)
                {
                    _shotReady = Time.time + 1 / _fireRate;
                    Shoot(350f);
                }
            }
        }



        private void Shoot(float bulletSpeed)
        {
            GameObject newBullet = Instantiate(bullet, _shootPoint.position, _shootPoint.rotation);
            newBullet.GetComponent<Rigidbody2D>().AddForce(newBullet.transform.right * bulletSpeed);
            Destroy(newBullet, 3f);
        }
    }
}
