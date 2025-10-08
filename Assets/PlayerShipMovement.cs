using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class PlayerShipMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidad de movimiento
    public float smoothTime = 0.3f; // Tiempo de suavizado

    private Vector3 targetPosition; // Posición objetivo a la que se moverá la nave
    private Vector3 velocity = Vector3.zero; // Velocidad actual de la interpolación
    public Camera cam;
    public Rigidbody2D rb;
    public float limite;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        //rb.velocity = new Vector2 (Mathf.Clamp(rb.velocity.x,))
        

        // Obtener la posición del mouse en el mundo
        Vector3 mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f; // Asegurar que la posición del mouse esté en el mismo plano que la nave

        // Rotar hacia el mouse
        RotateTowardsMouse(mousePosition);

        // Interpolar suavemente hacia la posición del mouse
        targetPosition = Vector3.SmoothDamp(targetPosition, mousePosition, ref velocity, smoothTime);

        // Mover la nave hacia la posición objetivo
        transform.position = Vector3.Lerp(transform.position, targetPosition, Mathf.Clamp(moveSpeed, 0, limite) * Time.deltaTime);
       
    }

    void RotateTowardsMouse(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, smoothTime);
    }
}
