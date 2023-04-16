using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Character;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudScript : MonoBehaviour
{
    // SCRIPTS
    private CharacterCore core;
    private WeaponManagerScript wh;

    // HEARTS
    private GameObject _h5;
    private GameObject _h4;
    private GameObject _h3;
    private GameObject _h2;
    private GameObject _h1;
    
    // ARMOR
    private GameObject _a5;
    private GameObject _a4;
    private GameObject _a3;
    private GameObject _a2;
    private GameObject _a1;
    
    // WEAPON
    private TextMeshProUGUI _ammo;
    private Image _reload;
    private Image _weapon;
    
    // DASH
    private TextMeshProUGUI _dash;
    private Image _dashImage;


    private void Awake()
    {
        // SCRIPTS
        var root = transform.root;
        core = root.GetComponent<CharacterCore>();
        wh = root.GetComponent<WeaponManagerScript>();
        
        // HEARTS
        var hIcons = transform.Find("Health");
        _h5 = hIcons.Find("H5").gameObject;
        _h4 = hIcons.Find("H4").gameObject;
        _h3 = hIcons.Find("H3").gameObject;
        _h2 = hIcons.Find("H2").gameObject;
        _h1 = hIcons.Find("H1").gameObject;
        
        // ARMOR
        var aIcons = transform.Find("Armor");
        _a5 = aIcons.Find("A5").gameObject;
        _a4 = aIcons.Find("A4").gameObject;
        _a3 = aIcons.Find("A3").gameObject;
        _a2 = aIcons.Find("A2").gameObject;
        _a1 = aIcons.Find("A1").gameObject;

        // WEAPON
        _weapon = transform.Find("Weapon").Find("Box").Find("CurrentWeapon").GetComponent<Image>();
        _reload = transform.Find("Weapon").Find("Reloading").GetComponent<Image>();
        _reload.gameObject.SetActive(false);
        _ammo = transform.Find("Weapon").Find("Ammo").GetComponent<TextMeshProUGUI>();
        
        // DASH
        _dash = transform.Find("Skill1").Find("CD").GetComponent<TextMeshProUGUI>();
        _dashImage = transform.Find("Skill1").Find("Box").Find("Icon").GetComponent<Image>();
    }


    
    public void UpdateDashText(bool isReady)
    {
        if (_dash is null) return;
        _dash.text = isReady ? "READY" : "...";
        _dashImage.color = isReady ? Color.white : new Color(1f, 1f, 1f, .25f);
    }
    


    public void Reload(bool reloading)
    {
        if (_reload is null) return;
        _reload.gameObject.SetActive(reloading);
    }
    
    
    

    public void UpdateAmmo(int ammo, int max)
    {
        if (_ammo is null) return;
        _ammo.text = ammo == -1 ? "INF." : $"{ammo}";
    }
    
    
    
    
    public void UpdateWeaponSprite(Sprite sprite)
    {
        if (_weapon is null) return;
        _weapon.sprite = sprite;
    }
    
    
    
    
    public void UpdateHealth(int health)
    {
        if (_h1 is null) return;
        
        switch (health)
        {
            default:
                _h5.SetActive(true);
                _h4.SetActive(true);
                _h3.SetActive(true);
                _h2.SetActive(true);
                _h1.SetActive(true);
                return;
            
            case 4:
                _h5.SetActive(false);
                _h4.SetActive(true);
                _h3.SetActive(true);
                _h2.SetActive(true);
                _h1.SetActive(true);
                return;
            
            case 3:
                _h5.SetActive(false);
                _h4.SetActive(false);
                _h3.SetActive(true);
                _h2.SetActive(true);
                _h1.SetActive(true);
                return;
            
            case 2:
                _h5.SetActive(false);
                _h4.SetActive(false);
                _h3.SetActive(false);
                _h2.SetActive(true);
                _h1.SetActive(true);
                return;
            
            case 1:
                _h5.SetActive(false);
                _h4.SetActive(false);
                _h3.SetActive(false);
                _h2.SetActive(false);
                _h1.SetActive(true);
                return;
            
            case 0:
                _h5.SetActive(false);
                _h4.SetActive(false);
                _h3.SetActive(false);
                _h2.SetActive(false);
                _h1.SetActive(false);
                return;
        }
    }
    
    public void UpdateArmor(int armor)
    {
        if (_a1 is null) return;
        
        switch (armor)
        {
            default:
                _a5.SetActive(true);
                _a4.SetActive(true);
                _a3.SetActive(true);
                _a2.SetActive(true);
                _a1.SetActive(true);
                return;
            
            case 4:
                _a5.SetActive(false);
                _a4.SetActive(true);
                _a3.SetActive(true);
                _a2.SetActive(true);
                _a1.SetActive(true);
                return;
            
            case 3:
                _a5.SetActive(false);
                _a4.SetActive(false);
                _a3.SetActive(true);
                _a2.SetActive(true);
                _a1.SetActive(true);
                return;
            
            case 2:
                _a5.SetActive(false);
                _a4.SetActive(false);
                _a3.SetActive(false);
                _a2.SetActive(true);
                _a1.SetActive(true);
                return;
            
            case 1:
                _a5.SetActive(false);
                _a4.SetActive(false);
                _a3.SetActive(false);
                _a2.SetActive(false);
                _a1.SetActive(true);
                return;
            
            case 0:
                _a5.SetActive(false);
                _a4.SetActive(false);
                _a3.SetActive(false);
                _a2.SetActive(false);
                _a1.SetActive(false);
                return;
        }
    }
}
