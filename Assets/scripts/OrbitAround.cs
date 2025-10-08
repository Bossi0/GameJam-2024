using UnityEngine;

public class OrbitManager : MonoBehaviour
{
    public Transform centerPoint; // Referencia al objeto que actúa como centro (planeta)
    public GameObject[] objectsToOrbit; // Objetos que serán controlados para orbitar
    public float radius = 2f; // Radio de la órbita común
    public float orbitSpeed = 2f; // Velocidad de órbita común

    private float[] startAngles; // Arreglo para almacenar los ángulos iniciales de órbita

    void Start()
    {
        startAngles = new float[objectsToOrbit.Length];

        // Calcular el ángulo de separación entre cada objeto
        float angleStep = 360f / objectsToOrbit.Length;

        // Configurar cada objeto para que orbite alrededor del centro
        for (int i = 0; i < objectsToOrbit.Length; i++)
        {
            GameObject obj = objectsToOrbit[i];
            float angle = i * angleStep;
            startAngles[i] = angle;

            OrbitObject orbitScript = obj.AddComponent<OrbitObject>();
            orbitScript.Initialize(centerPoint, radius, orbitSpeed, angle);
        }
    }

    void Update()
    {
        // Actualizar la posición de los objetos que orbitan
        for (int i = 0; i < objectsToOrbit.Length; i++)
        {
            float angle = startAngles[i] + orbitSpeed * Time.time;
            Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0) * radius;
            objectsToOrbit[i].transform.position = centerPoint.position + offset;
        }
    }
}

public class OrbitObject : MonoBehaviour
{
    private Transform centerPoint; // Referencia al objeto que actúa como centro (planeta)
    private float radius; // Radio de la órbita
    private float orbitSpeed; // Velocidad de órbita
    private float startAngle; // Ángulo inicial de órbita

    public void Initialize(Transform center, float r, float speed, float angle)
    {
        centerPoint = center;
        radius = r;
        orbitSpeed = speed;
        startAngle = angle;
    }

    void Update()
    {
        // Calcular la posición en la órbita
        float angle = startAngle + orbitSpeed * Time.time;
        Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0) * radius;
        transform.position = centerPoint.position + offset;
    }
}
