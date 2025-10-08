using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class shoot : MonoBehaviour
{
    public GameObject bullet;
    public float fuerzabala, cooldowns;
    public AudioSource audi;
    public AudioClip clip;
    private bool perdiendo, bajando;
    public lasergun scriplaser;
    public Text te;
    void Start()
    {

    }
    public IEnumerator cool()
    {
        bajando = true;
        yield return new WaitForSeconds(cooldowns);
        bajando = false;

    }
    // Update is called once per frame
    void Update()
    {
        te.text = MoneyManager.instance.currentMoney.ToString();


        if (Input.GetKeyDown(KeyCode.Mouse0) && !bajando)
        {
            GameObject obj = Instantiate(bullet);
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation;
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            rb.AddForce(transform.right * fuerzabala, ForceMode2D.Impulse);
            Destroy(obj, 4);
            audi.PlayOneShot(clip);
        }


        if (Input.GetKeyDown(KeyCode.Mouse1) && !scriplaser.enabled)
        {
            perdiendo = true;
        }
        if (Input.GetKeyDown(KeyCode.Mouse1) && scriplaser.enabled)
        {
            perdiendo = true;
        }
        if (perdiendo && parry.shared.energia >= 1 && scriplaser.enabled)
        {
            parry.shared.energia -= 0.2f;
        }
        if (perdiendo && parry.shared.energia >= 1 && !scriplaser.enabled)
        {
            parry.shared.energia -= 10f;
        }
        if (parry.shared.energia <= 0.99f)
        {
            perdiendo = false;
        }
    }
   
    }

