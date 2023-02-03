using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Items
{
    public abstract class ItemScript : MonoBehaviour
    {
        public abstract string Name { get; protected set; }
    }
}
