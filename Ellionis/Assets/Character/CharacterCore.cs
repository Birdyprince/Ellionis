using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;



namespace Character
{
    public class CharacterCore : MonoBehaviour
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

        public int Health { get; set; } = 5;
        public int Armor { get; set; } = 5;
        public PlayerController pc;

        private HudScript HUD;
        private SpriteRenderer spriteRenderer;
        private Color originalColor;
        private bool isArmorBlinking = false;
        private float blinkDuration = 0.5f;

        private PhotonView _view;


        // Pour la barre d'experience => skill point 
        private Image ExperienceBar;
         //private Text PlayerLevelTxt;
        public int playerlvl = 1;
        public float currentXp = 0;
        public float MaxXP = 100 ;
        public float rateXP;
        private TextMeshProUGUI PlayerLevelTxt; // Changez la déclaration de la variable
        // Pour le Skill Tree :
        private PlayerSkills playerSkills;

        public event Action PlayerConnected;


        private Collider2D[] _collisions = new Collider2D[10];
        [SerializeField] private LayerMask ennemyBulletLayer;

        private void Awake()
        {
            _view = GetComponent<PhotonView>();
            HUD = transform.Find("Camera").Find("HUD").GetComponent<HudScript>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            originalColor = spriteRenderer.color; // sinon il devient invisble lors des blinks
             
            // niveau d'xp 
            ExperienceBar = GameObject.Find("backgroundXP").GetComponent<Image>();
            // PlayerLevelTxt = GameObject.Find("PlayerLevelTxt").GetComponent<Text>();
            PlayerLevelTxt = GameObject.Find("PlayerLevelTxt").GetComponent<TextMeshProUGUI>(); 
            //skill tree 
            playerSkills = new PlayerSkills();
            //   playerSkills.OnSkillUnlocked += pc.PlayerSkills_OnSkillsUnlocked; // event => playercontroller pour les skills 

        }
        

        void Update()
        {
            // Test :
            if (Input.GetKeyDown(KeyCode.F12))
            {
                Debug.Log("xxp + 50");
                currentXp += 50; 
            }
            
            // si on a assez d'xp 
            if (currentXp >= MaxXP)
            {
                float rest = currentXp - MaxXP;
                playerlvl += 1;
                PlayerLevelTxt.text = "Player level : " + playerlvl;
                currentXp = 0 + rest;
                MaxXP = MaxXP * rateXP;
                AddSkillPoint();
            }
            // pour la barre de lvl : 
            float percentageXP = ((currentXp * 100) / MaxXP) / 100;
            
            ExperienceBar.fillAmount  = percentageXP;
            
            
            
            HUD.UpdateHealth(Health);
            HUD.UpdateArmor(Armor);
            if (Input.GetKeyDown(KeyCode.DownArrow)) TakeDamage();
            if (Input.GetKeyDown(KeyCode.LeftArrow)) Heal();
            if (Input.GetKeyDown(KeyCode.RightArrow)) AddArmor();
            
            
            
            Physics2D.OverlapCircleNonAlloc(transform.position, .3f, _collisions, ennemyBulletLayer);
            
            foreach (Collider2D hit in _collisions)
            {
                if (hit != null && hit.CompareTag("EnemyBullet"))
                {
                    // TakeDamage(hit.gameObject.GetComponent<BulletScript>().Damage);
                    if (_view.IsMine) _view.RPC("TakeDamage", RpcTarget.All, hit.gameObject.GetComponent<BulletScript>().Damage);
                    if (_view.IsMine && Health <= 0) _view.RPC("Die", RpcTarget.All);
                    Destroy(hit.gameObject);
                }
            }
        }


        [PunRPC]
        private void Die()
        {
            GetComponent<PlayerController>().animator.SetTrigger("Death");
            GetComponent<PlayerController>().rb2d.bodyType = RigidbodyType2D.Static;
        }
        
        
        
        public void AddSkillPoint()
        {
            playerSkills.AddSkillPoint();
        }
        public void NotifyPlayerConnected() 
        {
            PlayerConnected?.Invoke();
        }
        
        [PunRPC]
        public void TakeDamage(int damage = 1)
        {
            if (damage < 1) return;
            
            StartCoroutine(Blink());
            
            if (Armor > 0)
            {
                Armor = Armor - damage < 0 ? 0 : Armor - damage;
            }
            else 
            {
                Health = Health - damage < 0 ? 0 : Health - damage;
            }
            
            HUD.UpdateHealth(Health);
            HUD.UpdateArmor(Armor);
        }

        
        
        public void DamageHealth(int damage = 1)
        {
            if (damage < 1) return;
            Health = Health - damage < 0 ? 0 : Health - damage;
            HUD.UpdateHealth(Health);
        }

        public void DamageArmor(int damage = 1)
        {
            if (damage < 1) return;
            Armor = Armor - damage < 0 ? 0 : Armor - damage;
            HUD.UpdateArmor(Armor);
        }

        public void Heal(int health = 1)
        {
            if (health < 1) return;
            Health = Health + health > 5 ? 5 : Health + health;
            HUD.UpdateHealth(Health);
        }

        public void AddArmor(int armor = 1)
        {
            if (armor < 1) return;
            Armor = Armor + armor > 5 ? 5 : Armor + armor;
            HUD.UpdateArmor(Armor);
        }
        
        IEnumerator Blink()
        {
            isArmorBlinking = true;
            spriteRenderer.color = Color.gray;
            yield return new WaitForSeconds(blinkDuration);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(blinkDuration);
            isArmorBlinking = false;
        }
        
        // pour que les mobs donne de l'xp :
        public void AddExperience(float amount)
        {
            currentXp += amount;
        }
        
        // Condition d'utiliser les skills :
        public bool canuseDash()
        {
            if (playerSkills != null)
            {
                Debug.Log("dash can be used ");
                return playerSkills.IsSkillUnlocked(PlayerSkills.SkillType.Dash);
                
            }
            return false;
        }
        
        public bool canusehealthMax1()
        {
            return playerSkills.IsSkillUnlocked(PlayerSkills.SkillType.HealthMax_1);
        }

        public PlayerSkills GetPlayerSkills()
        {
            return playerSkills;
        }
    }
    
    
}