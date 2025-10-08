using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Referencia al jugador que la cámara seguirá
    public float smoothSpeed = 0.125f; // Velocidad de suavizado de movimiento de la cámara
    public Vector3 offset; // Distancia entre la cámara y el jugador

    void LateUpdate()
    {
        if (target != null)
        {
            // Calcular la posición deseada de la cámara sumando el offset al jugador
            Vector3 desiredPosition = target.position + offset;

            // Interpolación suave entre la posición actual de la cámara y la posición deseada
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

            // Asignar la nueva posición a la cámara
            transform.position = smoothedPosition;
        }
    }
    public void Stoped()
    {
        
            Animator anim = this.GetComponent<Animator>();
            anim.SetBool("danio", false);
    }
}
