using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Playerlimits : MonoBehaviour
{
    // Objetos que representan los límites del área jugable
    public Transform minXLimit;
    public Transform maxXLimit;
    public Transform minYLimit;
    public Transform maxYLimit;

    void LateUpdate()
    {
        // Obtener la posición actual del jugador
        Vector3 currentPosition = transform.position;

        // Limitar la posición del jugador dentro de los límites
        float clampedX = Mathf.Clamp(currentPosition.x, minXLimit.position.x, maxXLimit.position.x);
        float clampedY = Mathf.Clamp(currentPosition.y, minYLimit.position.y, maxYLimit.position.y);

        // Actualizar la posición del jugador solo si ha sido clamped
        if (currentPosition.x != clampedX || currentPosition.y != clampedY)
        {
            transform.position = new Vector3(clampedX, clampedY, currentPosition.z);
        }
    }
}
