using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Crosshair
{
    public class CrosshairScript : MonoBehaviour
    {
        // SCRIPT A APPLIQUER A UN SPRITE POUR QU'IL SUIVE LE CURSEUR

        private void Start()
        {
            Cursor.visible = false;
        }

        void Update()
        {
            Vector2 cursorPosition = Camera.main!.ScreenToWorldPoint(Input.mousePosition);
            transform.position = cursorPosition;
        }
    }
}
