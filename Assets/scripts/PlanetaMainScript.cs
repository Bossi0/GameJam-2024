using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetaMainScript : MonoBehaviour
{
    public GameObject[] objectsToTrack; // Lista de objetos a seguir

    void Start()
    {
        // Comenzar a verificar cuando todos los objetos a seguir hayan sido destruidos
        StartCoroutine(CheckObjectsDestroyed());
    }

    IEnumerator CheckObjectsDestroyed()
    {
        // Esperar un pequeño momento antes de comenzar la verificación
        yield return new WaitForSeconds(1f);

        // Mantener un registro de cuántos objetos han sido destruidos
        int destroyedCount = 0;

        // Verificar continuamente hasta que todos los objetos a seguir hayan sido destruidos
        while (destroyedCount < objectsToTrack.Length)
        {
            // Contar cuántos objetos han sido destruidos
            destroyedCount = 0;
            foreach (GameObject obj in objectsToTrack)
            {
                if (obj == null)
                {
                    destroyedCount++;
                }
            }

            // Esperar un corto tiempo antes de volver a verificar
            yield return new WaitForSeconds(0.5f);
        }

        // Cuando todos los objetos hayan sido destruidos, realizar la acción deseada
        PerformAction();
    }

    void PerformAction()
    {
        // Aquí es donde realizas la acción deseada una vez que todos los objetos hayan sido destruidos
        Debug.Log("Todos los objetos han sido destruidos. Realizando acción...");
        GetComponent<activator>().enabled = true;
        // Puedes agregar aquí el código para activar una animación, cargar una nueva escena, etc.
    }
}
