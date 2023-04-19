using System;
using System.Collections;
using System.Collections.Generic;
using Character;
using Photon.Pun;
using Unity.VisualScripting;
using UnityEngine;

public class ChestScript : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private LayerMask playerLayer;
    private const float Radius = 1.5f;
    private bool _opened = false;
    private Collider2D[] _results = new Collider2D[10];

    private PhotonView _view;

    private void Awake()
    {
        _view = GetComponent<PhotonView>();
    }

    private void Update()
    {
        if (!_opened) DetectPlayer();
    }

    private void DetectPlayer()
    {
        Physics2D.OverlapCircleNonAlloc(transform.position, Radius, _results, playerLayer);

        foreach (Collider2D hit in _results)
        {
            if (hit != null && hit.CompareTag("Player"))
            {
                _opened = true;
                _animator.SetTrigger("Open");
                
                if (hit.GetComponent<WeaponManagerScript>().view.IsMine) 
                    OpenChest(hit.GetComponent<WeaponManagerScript>());
            }
        }
    }

    private void OpenChest(WeaponManagerScript player)
    {
        string[] weapons = { "AssaultRifle", "Bow", "MagicWand", "SmallGun", "Banana", "Axe" };      // Armes disponibles dans le coffre
        int stop = weapons.Length;                                      // Variable anti boucle infinie
        bool done = false;                                              // Bool messager
        HashSet<int> usedValues = new HashSet<int>();                   // Pour ne pas drop deux fois la même arme

        while (!done && stop > 0)
        {
            int rd;                                                     // RNG
            do
            {
                rd = new System.Random().Next(0, weapons.Length);       
            } while (usedValues.Contains(rd));                          // Pour ne pas drop deux fois la même arme
            usedValues.Add(rd);
            string weapon = weapons[rd];
            
            if (!player.IsEquipped(weapon))                             // Si l'arme est déjà équippée, on reroll
            {
                player.AddWeaponByName(weapon);
                done = true;
            }

            stop--;
        }
    }
}
