using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Items.Gun
{
    public abstract class GunScript : ItemScript
    {
        public abstract int Damage { get; protected set; }
    }
}
