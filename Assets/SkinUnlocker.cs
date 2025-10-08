using UnityEngine;

public class SkinUnlocker : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerPrefs.SetInt("Skin1Unlocked", 1); // Marca la skin 1 como desbloqueada
            Debug.Log("Skin 1 desbloqueada!");

            // Aquí podrías agregar cualquier otra lógica adicional que quieras ejecutar al desbloquear la skin 1

            // Finalmente, puedes desactivar este objeto si es un objeto desechable después de desbloquear la skin
            gameObject.SetActive(false);
        }

    }

}

