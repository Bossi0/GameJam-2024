using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class laser : MonoBehaviour
{
    public float laserDuration = 2f; 
    public float damagePerSecond = 10f; 
    public float laserLength = 10f; 
    private LineRenderer lineRenderer;
    private float timer;
    private Vector3 initialDirection;
    public GameObject disparador;
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        timer = laserDuration;
        lineRenderer.positionCount = 2; 
        lasergun.raio = true;
    }

    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            DrawLaser();
        }
        else
        {
            lineRenderer.enabled = false;
            Destroy(gameObject);
        }
        
    }
    public void SetInitialDirection(Vector3 direction)
    {
        initialDirection = direction;
    }
    void DrawLaser()
    {
        lineRenderer.SetPosition(0, Vector3.zero); 
        lineRenderer.SetPosition(1, Vector3.zero + disparador.transform.right * laserLength);
    }

    
}
