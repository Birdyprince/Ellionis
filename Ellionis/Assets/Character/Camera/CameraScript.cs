using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;
    public float damping;
    
    private Vector3 _velocity = Vector3.zero;
    
    void FixedUpdate()
    {
        var position = transform.position;
        
        Vector3 movePosition = target.position + offset;
        Vector3 mousePosition = Input.mousePosition;
        mousePosition = GetComponent<Camera>().ScreenToWorldPoint(mousePosition);
        Vector3 direction = (mousePosition - position).normalized;

        position = Vector3.SmoothDamp(position, movePosition, ref _velocity, damping);
        position += direction * 5f * Time.deltaTime;
        transform.position = position;
    }
}
