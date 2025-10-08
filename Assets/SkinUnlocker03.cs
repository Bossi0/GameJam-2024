using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkinUnlocker03 : MonoBehaviour
{

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerPrefs.SetInt("Skin3Unlocked", 1); // Marca la skin 1 como desbloqueada
                Debug.Log("Skin 3 desbloqueada!");

                // Aquí podrías agregar cualquier otra lógica adicional que quieras ejecutar al desbloquear la skin 1

                // Finalmente, puedes desactivar este objeto si es un objeto desechable después de desbloquear la skin
                gameObject.SetActive(false);
            }

        }

 
}
