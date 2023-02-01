using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCore : MonoBehaviour
{
    // PUBLIC ATTRIBUTES
    public int Health { get; private set; } = 5;
    public int Armor { get; private set; } = 0;
    
    // PRIVATE ATTRIBUTES
    private PlayerController _pc;

    void Start()
    {
        _pc = GetComponent<PlayerController>();
    }
    
    void Update()
    {
    }

    public void TakeDamage(int damage = 1)
    {
        if (Armor > 0)
        {
            if (Armor - damage < 0) Armor = 0;
            else Armor -= damage;
        }
        else
        {
            Health -= damage;
        }
    }
}
