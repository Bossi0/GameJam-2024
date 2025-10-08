using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class coordenada : MonoBehaviour
{
    public Text te;
    public Transform[] planeta1;
    private Transform planeta;
    public static int i;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        float planetas = Vector3.Distance(planeta1[i].position, transform.position);
        
        te.text = planetas.ToString("F0") + "m";
    }
}
