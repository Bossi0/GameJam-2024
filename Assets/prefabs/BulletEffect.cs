using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletEffect : MonoBehaviour
{
    public float disapear;
    void Start()
    {
        Invoke("ExplosionStop", disapear);
    }

    void ExplosionStop()
    {
        Destroy(gameObject);
    }
}
