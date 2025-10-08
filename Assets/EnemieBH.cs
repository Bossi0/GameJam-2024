using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;
using UnityEngine.Rendering.PostProcessing;
public class EnemieBH : MonoBehaviour
{
    private float speed;
    [SerializeField] private float AttackDistance;
    [SerializeField] private Transform target;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float normalSpeed;
    private Vector2 direction;
    private Rigidbody2D rigidbody;
    private Vector2 moveDirection;
    [SerializeField] Camera cam;
    public int moneyValue = 10;
    [SerializeField] private GameObject deadEffect;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        target = GameObject.Find("player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        speed = normalSpeed;
    }


    private void Update()
    {
        

        if (Vector3.Distance(transform.position, target.position) <= AttackDistance)
        {
            direction = (target.position - transform.position).normalized;
            moveDirection = direction;
            speed = normalSpeed;
        }
        else
        {
            rigidbody.velocity = Vector3.zero;
        }

        rigidbody.velocity = new Vector2(moveDirection.x * speed, moveDirection.y * speed);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            {
                print("wa");
                Instantiate(deadEffect, gameObject.transform.position, Quaternion.identity);
                parry.shared.vida -= 5f;
                GameObject cam = GameObject.Find("Camera");
                Animator anim = cam.GetComponent<Animator>();
                anim.SetBool("danio", true);
                Destroy(gameObject,0.1f);
            }
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("bulelt"))
        {
            Destruirpe();
            Destroy(collision.gameObject);

        }
        if (collision.CompareTag("bulletGrande"))
        {
            Destruirpe();
            Destroy(collision.gameObject, 5);
        }
    }
    public void Destruirpe()
    {
        MoneyManager.instance.AddMoney(moneyValue);
        Instantiate(deadEffect, gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    




}