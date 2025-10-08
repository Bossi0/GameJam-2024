using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class yonduShot : MonoBehaviour
{
    public GameObject yondu;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            Instantiate(yondu, transform.position, Quaternion.identity);
        }
    }
}
