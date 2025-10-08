using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shoot1 : MonoBehaviour
{
    public GameObject bullet;
    public float fuerzabala;
    public AudioSource audi;
    public AudioClip clip;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse1))
        {
            GameObject obj = Instantiate(bullet);
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation; 
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            rb.AddForce(transform.right   * fuerzabala, ForceMode2D.Impulse);
            Destroy(obj,4);
            audi.PlayOneShot(clip);//
            
        }
    }
}
