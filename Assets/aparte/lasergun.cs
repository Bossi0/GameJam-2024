using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lasergun : MonoBehaviour
{
    public GameObject laserPrefab;
    public Transform laserSpawnPoint;
    public GameObject cargando;
    GameObject child;
    public float carga;
    public Camera cam;
    private bool cambool, cambool2;
    public static bool raio;
    public LayerMask leier;
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Mouse1))
        {
            StartCoroutine(Shot());
        }
        if (raio)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, transform.right, 20, leier);

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider.CompareTag("enemigo"))
                {
                    hit.collider.GetComponent<EnemieBH>().Destruirpe();
                }
            }
        }
        if(child != null)
        {
            child.transform.position = transform.position;
            child.GetComponent<laser>().disparador = this.gameObject;
        }
        if(cambool)
        {
            if(cam.orthographicSize <= 6.9f)
            {
                cam.orthographicSize += 0.005f;
                if (cam.orthographicSize > 6.9f)
                {
                    cambool = false;

                }
            }
        }
        else if (cambool2)
        {
            cam.orthographicSize -= 0.005f;
            if (cam.orthographicSize <= 6.1f)
            {
                cambool2 = false;
            }

        }
    }
    public IEnumerator Shot()
    {

        cargando.SetActive(true);
        cambool = true;

        yield return new WaitForSeconds(carga);
        FireLaser();
        yield return new WaitForSeconds(1);
        cambool2 = true;
        yield return new WaitForSeconds(3);
        cargando.SetActive(false);
        raio = false;
    }
    void FireLaser()
    {
        child = Instantiate(laserPrefab);
        laser laserBeam = child.GetComponent<laser>();
        if (laserBeam != null)
        {
            laserBeam.SetInitialDirection(laserSpawnPoint.up);
        }
    }
}
