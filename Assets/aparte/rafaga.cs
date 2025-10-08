using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rafaga : MonoBehaviour
{
    public GameObject bullet;
    public float rate, balasatirar, fuerzabala, cooldown;
    public AudioSource audi;
    private int balasTiradas, stop; 
    public AudioClip clip;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse1))
        {
            balasTiradas = 0;
            stop = 0;
            StartCoroutine(Raf());
        }
        if (balasTiradas >= balasatirar)
        {
            stop = 1;

        }
    }
    public IEnumerator Raf()
    {if(stop == 0)
        {
            GameObject obj = Instantiate(bullet);
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation;
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            rb.AddForce(transform.right * fuerzabala, ForceMode2D.Impulse);
            Destroy(obj, 4);
            audi.PlayOneShot(clip);
            balasTiradas++;
        }
        yield return new WaitForSeconds(rate);
        if(stop == 0)
        {
            StartCoroutine(Raf());
        }

    }
    
}
