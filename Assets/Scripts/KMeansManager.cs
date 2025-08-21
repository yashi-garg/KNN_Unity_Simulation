using System.Collections.Generic;
using UnityEngine;

public class KMeansManager : MonoBehaviour
{
    public GameObject dataPointPrefab;
    public GameObject clusterCenterPrefab;

    public int numPoints = 20; // More points
    public int k = 3; // Number of clusters

    private List<GameObject> dataPoints = new();
    private List<GameObject> clusterCenters = new();
    private Dictionary<GameObject, int> pointAssignments = new();

    void Start()
    {
        GenerateDataPoints();
        GenerateClusterCenters();
        InvokeRepeating(nameof(RunKMeansStep), 1f, 2f); // Run step every 2 seconds
    }

    void GenerateDataPoints()
    {
        for (int i = 0; i < numPoints; i++)
        {
            Vector2 pos = new(Random.Range(-8f, 8f), Random.Range(-5f, 5f)); // More scattered
            GameObject point = Instantiate(dataPointPrefab, pos, Quaternion.identity);
            dataPoints.Add(point);
        }
    }

    void GenerateClusterCenters()
    {
        for (int i = 0; i < k; i++)
        {
            Vector2 pos = new(Random.Range(-8f, 8f), Random.Range(-5f, 5f)); // Also scattered
            GameObject center = Instantiate(clusterCenterPrefab, pos, Quaternion.identity);
            clusterCenters.Add(center);
        }
    }

    void RunKMeansStep()
    {
        AssignPointsToClusters();
        UpdateClusterCenters();
    }

    void AssignPointsToClusters()
    {
        foreach (GameObject point in dataPoints)
        {
            int closest = -1;
            float minDist = float.MaxValue;
            for (int i = 0; i < clusterCenters.Count; i++)
            {
                float dist = Vector2.Distance(point.transform.position, clusterCenters[i].transform.position);
                if (dist < minDist)
                {
                    minDist = dist;
                    closest = i;
                }
            }

            pointAssignments[point] = closest;

            // Color points based on cluster
            Color[] clusterColors = { Color.red, Color.blue, Color.green, Color.magenta };
            point.GetComponent<SpriteRenderer>().color = clusterColors[closest % clusterColors.Length];
        }
    }

    void UpdateClusterCenters()
    {
        for (int i = 0; i < k; i++)
        {
            Vector2 sum = Vector2.zero;
            int count = 0;

            foreach (var pair in pointAssignments)
            {
                if (pair.Value == i)
                {
                    sum += (Vector2)pair.Key.transform.position;
                    count++;
                }
            }

            if (count > 0)
            {
                Vector2 newPos = sum / count;
                StartCoroutine(MoveCenterSmoothly(clusterCenters[i], newPos));
            }
        }
    }

    public bool TryGetAssignment(GameObject point, out int clusterIndex)
    {
        return pointAssignments.TryGetValue(point, out clusterIndex);
    }

    public Vector2 GetClusterPosition(int index)
    {
        if (index >= 0 && index < clusterCenters.Count)
            return clusterCenters[index].transform.position;
        return Vector2.zero;
    }

    System.Collections.IEnumerator MoveCenterSmoothly(GameObject center, Vector2 target)
    {
        float t = 0;
        Vector2 start = center.transform.position;
        while (t < 1f)
        {
            center.transform.position = Vector2.Lerp(start, target, t);
            t += Time.deltaTime;
            yield return null;
        }
        center.transform.position = target;
    }
}
