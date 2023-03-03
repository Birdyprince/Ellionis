using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dashmove : MonoBehaviour
{
    private Rigidbody2D rb;
    public float DashSpeed;
    private float DashTime;
    public float startDashTime;
    private int direction;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        DashTime = startDashTime;
    }

    private void Update()
    {
        if (direction == 0)
        {
            if ((Input.GetKey(KeyCode.LeftArrow) && Input.GetKeyDown(KeyCode.Z)))
            {
                direction = 1;
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                direction = 2;
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                direction = 3;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                direction = 4;
            }
            
        }
        else
        {
            if (DashTime <= 0)
            {
                direction = 0;
                DashTime = startDashTime;
                rb.velocity = Vector2.zero;
            }
            else
            {
                DashTime -= Time.deltaTime;
                if (direction ==1)
                {
                    rb.velocity = Vector2.left * DashSpeed;
                }
                else if (direction ==2)
                {
                    rb.velocity = Vector2.right * DashSpeed;
                }
                else if (direction ==3)
                {
                    rb.velocity = Vector2.up * DashSpeed;
                }
                else if (direction ==4)
                {
                    rb.velocity = Vector2.down * DashSpeed;
                }
            }
        }
    }
}
