using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class parallax : MonoBehaviour
{
    public Transform player; // Referencia al transform del player (nave espacial)
    public Vector2 parallaxEffectMultiplier; // Multiplicador de efecto de parallax
    public float tileSizeX; // Tamaño del fondo en el eje X
    public float tileSizeY; // Tamaño del fondo en el eje Y

    private Vector3 lastPlayerPosition;
    private float offsetX;
    private float offsetY;

    void Start()
    {
        lastPlayerPosition = player.position;
        offsetX = tileSizeX * transform.localScale.x;
        offsetY = tileSizeY * transform.localScale.y;
    }

    void Update()
    {
        Vector3 deltaMovement = player.position - lastPlayerPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxEffectMultiplier.x, deltaMovement.y * parallaxEffectMultiplier.y);
        lastPlayerPosition = player.position;

        if (Mathf.Abs(player.position.x - transform.position.x) >= offsetX)
        {
            float offsetPositionX = (player.position.x - transform.position.x) % offsetX;
            transform.position = new Vector3(player.position.x + offsetPositionX, transform.position.y);
        }

        if (Mathf.Abs(player.position.y - transform.position.y) >= offsetY)
        {
            float offsetPositionY = (player.position.y - transform.position.y) % offsetY;
            transform.position = new Vector3(transform.position.x, player.position.y + offsetPositionY);
        }
    }
}