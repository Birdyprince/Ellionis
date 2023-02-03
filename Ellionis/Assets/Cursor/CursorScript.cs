using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorScript : MonoBehaviour
{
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
