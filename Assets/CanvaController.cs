using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvaController : MonoBehaviour
{
    public GameObject Menu;
    public bool isTouching;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isTouching)
        {
            if (Input.GetKeyDown("e"))
            {
                Time.timeScale = 0.0f;
                Menu.SetActive(true);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            isTouching = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        { isTouching = false; }
    }

    public void BackToGame()
    {
        Time.timeScale += 1.0f;
        Menu.SetActive(false);
    }
}
