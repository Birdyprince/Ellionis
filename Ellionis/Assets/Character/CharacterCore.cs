using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Character
{
    public class CharacterCore : MonoBehaviour
    {
        public int Health { get; private set; } = 5;
        public int Armor { get; private set; } = 0;
        public PlayerController pc;

        void Start()
        {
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
}