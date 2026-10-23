using UnityEngine;

public class MapLine : MonoBehaviour
{
    public MapNode node1, node2;
    public LineRenderer lineRenderer;
    private readonly Color activeColor = new Color(0, 1, 0.5f); //NOTE should make this a variable to allow changes later

    private void Update()
    {
        checkConnections();
    }
    public void checkConnections()
    {
        if (node1.active) lineRenderer.startColor    = activeColor;
        if (node2.active) lineRenderer.endColor      = activeColor;
    }
}
