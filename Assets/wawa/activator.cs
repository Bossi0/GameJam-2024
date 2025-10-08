using UnityEngine;

public class activator : MonoBehaviour
{
    public Spawner spawnerComponent; // Referencia al componente Spawner en este objeto

    private void Start()
    {
        // Obtener el componente Spawner adjunto a este objeto
        spawnerComponent = GetComponent<Spawner>();
        if (spawnerComponent == null)
        {
            Debug.LogError("No se encontró el componente Spawner en este objeto.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Verificar si se encontró el componente Spawner
            if (spawnerComponent != null)
            {
                spawnerComponent.enabled = true; // Activar el componente Spawner
            }
            else
            {
                Debug.LogWarning("El componente Spawner no está asignado en el TriggerActivator.");
            }
        }
    }
}
