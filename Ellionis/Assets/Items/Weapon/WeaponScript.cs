using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Items.Weapon
{
    public abstract class WeaponScript : ItemScript
    {
        public abstract int Damage { get; protected set; }
    }
}
