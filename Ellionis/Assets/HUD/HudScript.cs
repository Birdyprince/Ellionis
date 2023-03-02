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
    
    // WEAPON
    private TextMeshProUGUI _ammo;
    private Image _reload;
    private Image _weapon;


    private void Awake()
    {
        // SCRIPTS
        var root = transform.root;
        core = root.GetComponent<CharacterCore>();
        wh = root.GetComponent<WeaponManagerScript>();
        
        // HEARS
        var icons = transform.Find("Health");
        _h5 = icons.Find("H5").gameObject;
        _h4 = icons.Find("H4").gameObject;
        _h3 = icons.Find("H3").gameObject;
        _h2 = icons.Find("H2").gameObject;
        _h1 = icons.Find("H1").gameObject;

        // WEAPON
        _weapon = transform.Find("Weapon").Find("Box").Find("CurrentWeapon").GetComponent<Image>();
        _reload = transform.Find("Weapon").Find("Reloading").GetComponent<Image>();
        _reload.gameObject.SetActive(false);
        _ammo = transform.Find("Weapon").Find("Ammo").GetComponent<TextMeshProUGUI>();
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
}
