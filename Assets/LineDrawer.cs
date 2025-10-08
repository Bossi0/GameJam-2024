using UnityEngine;

public class LineDrawer : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public GameObject linePrefab;

    private GameObject line;

    void Start()
    {
        if (linePrefab == null)
        {
            Debug.LogError("Line prefab is missing.");
            return;
        }

        CreateLine();
    }

    void Update()
    {
        // Check if any point is null, destroy the line if so
        if (pointA == null || pointB == null)
        {
            DestroyLine();
            return;
        }

        // If line doesn't exist (points are not null), create it
        if (line == null)
        {
            CreateLine();
        }

        // Update line position, scale, and rotation
        Vector3 middlePoint = (pointA.position + pointB.position) / 2;
        line.transform.position = middlePoint;

        float distance = Vector3.Distance(pointA.position, pointB.position);
        line.transform.localScale = new Vector3(distance, line.transform.localScale.y, line.transform.localScale.z);

        Vector3 direction = pointB.position - pointA.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        line.transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void CreateLine()
    {
        // Destroy existing line if any
        DestroyLine();

        // Create new line object
        line = Instantiate(linePrefab,this.gameObject.transform);

    }

    public void DestroyLine()
    {
        // Check if line exists and destroy it
        if (line != null)
        {
            Destroy(line);
            line = null;
        }
    }
}
