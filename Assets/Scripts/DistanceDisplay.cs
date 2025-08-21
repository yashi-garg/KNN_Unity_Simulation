using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class DistanceDisplay : MonoBehaviour
{
    public Camera mainCamera;                 // assign or auto-find
    public KMeansManager kMeansManager;       // assign in inspector
    public TMP_Text distanceText;    // assign DistanceText UI element
    public Vector2 screenOffset = new Vector2(12f, -12f); // tooltip offset from mouse
    public float highlightScale = 1.25f;      // scale when hovered

    private GameObject lastHovered = null;
    private Vector3 lastScale;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (distanceText != null) distanceText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (mainCamera == null || kMeansManager == null || distanceText == null)
            return;

        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
        Vector2 world2D = new Vector2(worldPos.x, worldPos.y);

        // 2D overlap check (works with CircleCollider2D on data points)
        Collider2D hit = Physics2D.OverlapPoint(world2D);

        if (hit != null && hit.gameObject.CompareTag("DataPoint"))
        {
            GameObject point = hit.gameObject;

            // highlight hovered point (scale up)
            if (lastHovered != point)
            {
                ClearLastHover();
                lastHovered = point;
                lastScale = point.transform.localScale;
                point.transform.localScale = lastScale * highlightScale;
            }

            // get assigned cluster index and position from KMeansManager
            if (kMeansManager.TryGetAssignment(point, out int clusterIndex))
            {
                Vector2 centerPos = kMeansManager.GetClusterPosition(clusterIndex);
                float dist = Vector2.Distance(point.transform.position, centerPos);

                distanceText.text = $"Distance: {dist:F2}";
                distanceText.gameObject.SetActive(true);

                // position UI near mouse, ensure it stays inside screen
                Vector2 anchoredPos = mousePos + (Vector3)screenOffset;
                // simple clamp
                anchoredPos.x = Mathf.Clamp(anchoredPos.x, 5f, Screen.width - 5f);
                anchoredPos.y = Mathf.Clamp(anchoredPos.y, 5f, Screen.height - 5f);
                distanceText.rectTransform.position = anchoredPos;
            }
            else
            {
                distanceText.gameObject.SetActive(false);
            }
        }
        else
        {
            distanceText.gameObject.SetActive(false);
            ClearLastHover();
        }
    }

    private void ClearLastHover()
    {
        if (lastHovered != null)
        {
            lastHovered.transform.localScale = lastScale;
            lastHovered = null;
        }
    }
}
