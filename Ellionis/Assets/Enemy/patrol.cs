using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class patrol : MonoBehaviour
{
    public float speed;
    public Transform[] patrolpoint;
    public float waitTime;
    private int currentPointIndex = 0;
    private bool once = false;
    private void Update()
    {
        if (transform.position != patrolpoint[currentPointIndex].position)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolpoint[currentPointIndex].position,
                speed * Time.deltaTime);
        }
        else
        {
            if (once == false)
            {
                once = true;
                StartCoroutine(Wait());
            }
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(waitTime);
        if (currentPointIndex +1 < patrolpoint.Length )
        {
            currentPointIndex++;
        }  
        else
        {
            currentPointIndex = 0;
        }
        once = false;
    }
    
}
