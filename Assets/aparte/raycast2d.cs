using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class raycast2d : MonoBehaviour
{
    public GameObject tocado;
    RaycastHit2D hit;
    public LayerMask leier;
    public IEnumerator Tocadin()
    {
        if (tocado.GetComponent<SpriteRenderer>().isVisible)
        {
            Vector2 dir = (tocado.transform.position - transform.position).normalized;
            print(dir);
            hit = Physics2D.Raycast(transform.position, dir,Mathf.Infinity, leier);
            print(hit.collider);
            GameObject randomOb = hit.collider.gameObject;
            Debug.DrawRay(transform.position, dir, Color.red, 2f);
            SpriteRenderer sprite = randomOb.GetComponent<SpriteRenderer>();
            randomOb.transform.position = new Vector3(randomOb.transform.position.x + (dir.x * 0.3f), randomOb.transform.position.y + (dir.y * 0.3f), randomOb.transform.position.z);
            Transform scale = randomOb.transform;
            scale.localScale = new Vector2(scale.localScale.x + 0.04f, scale.localScale.y + 0.04f);
            sprite.color = Color.red;
            yield return new WaitForSeconds(0.5f);
            sprite.color = Color.white;
        }else
        {
            Destroy(tocado);
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            StartCoroutine(Tocadin());
        }
        Macercano();
    }
    public void Macercano()
    {
        GameObject[] objetosPosibles = GameObject.FindGameObjectsWithTag("enemigo");
        float floatmascercano = Mathf.Infinity;
        foreach (GameObject obj in objetosPosibles)
        {
            float distancia = Vector3.Distance(transform.position, obj.transform.position);
            if(distancia < floatmascercano)
            {
                floatmascercano = distancia;
                tocado = obj.gameObject;
            }
        }
    }
}
