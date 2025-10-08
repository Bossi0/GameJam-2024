using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class yondu : MonoBehaviour
{
    public float speed = 10f; 
    public float rotateSpeed = 300f; 
    public float lifeTime = 5f; 
    private Transform target;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        
        UpdateEnemyList();

        if (target == null || target.CompareTag("enemigo") == false)
        {
            
            target = GetClosestEnemy();
        }

        if (target == null)
        {
            return;
        }

        
        Vector2 direction = (Vector2)target.position - (Vector2)transform.position;
        direction.Normalize();

        float rotateAmount = Vector3.Cross(direction, transform.up).z;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.angularVelocity = -rotateAmount * rotateSpeed;
        rb.velocity = transform.up * speed;
    }

    private List<Transform> UpdateEnemyList()
    {
        List<Transform> enemies = new List<Transform>();
        GameObject[] enemyObjects = GameObject.FindGameObjectsWithTag("enemigo");
        foreach (GameObject enemy in enemyObjects)
        {
            enemies.Add(enemy.transform);
        }
        return enemies;
    }

    private Transform GetClosestEnemy()
    {
        List<Transform> enemies = UpdateEnemyList();
        Transform closestEnemy = null;
        float closestDistance = Mathf.Infinity;
        Vector2 currentPosition = transform.position;

        foreach (Transform enemy in enemies)
        {
            float distanceToEnemy = Vector2.Distance(currentPosition, enemy.position);
            if (distanceToEnemy < closestDistance)
            {
                closestDistance = distanceToEnemy;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemigo"))
        {
            if (collision.transform == target)
            {
                target = null;
            }
        }
    }
}
