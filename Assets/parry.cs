using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class parry : MonoBehaviour
{
    public static parry shared;
    public GameObject parri;
    public float energia, regenenergia, vida;
    public Slider slid, slidLive;
    public Text te;

    // Start is called before the first frame update
    private void Awake()
    {
        shared = this; 
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        slid.value = energia;
        slidLive.value = vida;
        te.text = energia.ToString("F1") + "%";

        energia = Mathf.Clamp(energia, 0, 100.000f);
        if(energia >= 100.1)
        {
            energia = 100.00f;
        }
        if (energia < 100.00f)
        {
            energia += regenenergia;
        }
        if(Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(Parr());
            parri.transform.position = transform.position;
            parri.transform.rotation = transform.rotation;
        }
    }
    public IEnumerator Parr()
    {
        parri.SetActive(true);

    yield return new WaitForSeconds(0.1f);
        parri.SetActive(false);
    }
}
