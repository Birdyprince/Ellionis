
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lasertreeg : MonoBehaviour
{
    
    public float rotationspeed;
    public float Visiondistance;
    public LineRenderer lineofsight;
    private void Update()
    {
        
        lineofsight.SetPosition(0,transform.position);
        transform.Rotate(Vector3.forward* rotationspeed * Time.deltaTime);
        RaycastHit2D hitinfo = Physics2D.Raycast(
            transform.position /* la ou ca commence  , on pourrait imaginer un truc different donc que un mosntre , puis la direction du laser */
            , transform.right, Visiondistance);
        if (hitinfo.collider != null )
        {
            Debug.DrawLine(transform.position,hitinfo.point , Color.magenta);
            lineofsight.SetPosition(1,hitinfo.point);
            lineofsight.startColor = Color.magenta;
            lineofsight.endColor = Color.magenta;
            if (hitinfo.collider.tag == "non des player ")
            {
                /* du coup on fait des trucs */
            }
        }
        else
        {
            Debug.DrawLine(transform.position, transform.position+ transform.right * Visiondistance ,Color.green);
            lineofsight.SetPosition(1,transform.position + transform.right * Visiondistance);
            lineofsight.startColor = Color.green ;
            lineofsight.endColor = Color.green ;
        }
    }
}
