using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ai_shoot_back : MonoBehaviour
{ 
    public float speed;
    public Transform target;
    public float minimundistance;
    public GameObject projectile;
    public float timebetweenshots;
    private float nextshottime;
  
    private void Update()
    {
        if (Time.time > nextshottime)
        {
            
             GameObject bullet =  Instantiate(projectile, transform.position, Quaternion.identity);
            nextshottime = Time.time + timebetweenshots;
            Destroy(bullet,3);
        }
        if (Vector2.Distance(transform.position, target.position) < minimundistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, -speed * Time.deltaTime);
        }
    }
}