using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoneScript : MonoBehaviour
{
    private HudScript HUD;
    [SerializeField] private Sprite hands;

    private void Awake()
    {
        HUD = transform.root.Find("Camera").Find("HUD").GetComponent<HudScript>();
    }

    private void OnEnable()
    {
        if (HUD is not null)
        {
            HUD.UpdateAmmo(-1, 0);
            HUD.UpdateWeaponSprite(hands);
        }
    }
}
