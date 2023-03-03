using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class bulletd : MonoBehaviour
{
    
    private Vector3 targetposition;
    public float speed;

    private void Start()
    {
        targetposition = FindObjectOfType<PlayerController>().transform.position;
    }
        
    private void Update()
    {

        transform.position = Vector2.MoveTowards(transform.position, targetposition, speed * Time.deltaTime);
        if (transform.position == targetposition)
        {
           
           
           /*
           
           
            et devra enlever de la vie , a faire sur le personnage*/
                
        }
            
            
            
    }

}
