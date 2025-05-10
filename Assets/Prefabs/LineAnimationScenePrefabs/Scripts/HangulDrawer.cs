using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HangulDrawer : MonoBehaviour
{
    [System.Serializable]
    public class Stroke
    {
        public Vector3[] points;
        public float drawDelay = 2f; // Time to wait before drawing this stroke
    }

    public List<Stroke> strokes = new List<Stroke>();
    public float drawDuration = 0.5f; // Time to draw each stroke
    public Color lineColor = Color.black;
    public float lineWidth = 0.01f;
    public Material lineMaterial;

    void Start()
    {
        StartCoroutine(DrawHangulCharacter());
    }

    IEnumerator DrawHangulCharacter()
    {

        foreach (Stroke stroke in strokes)
        {
            // Wait for any specified delay before this stroke
            yield return new WaitForSeconds(stroke.drawDelay);

            // Create a new GameObject for this stroke
            GameObject strokeObj = new GameObject("Stroke");
            strokeObj.transform.SetParent(transform);

            // Add a LineRenderer component
            LineRenderer lineRenderer = strokeObj.AddComponent<LineRenderer>();
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth;
            lineRenderer.numCornerVertices = 2;
            lineRenderer.numCapVertices = 2;
            lineRenderer.material = lineMaterial;
            lineRenderer.startColor = lineColor;
            lineRenderer.endColor = lineColor;

            // Setup animation
            lineRenderer.positionCount = stroke.points.Length;

            for (int i = 0; i < stroke.points.Length; i++)
            {
                lineRenderer.SetPosition(i, stroke.points[0]);
            }

            // Animate the stroke point by point
            float startTime = Time.time;
            float pointDuration = drawDuration / (stroke.points.Length - 1);

            for (int targetPoint = 1; targetPoint < stroke.points.Length; targetPoint++)
            {
                Vector3 startPos = stroke.points[targetPoint - 1];
                Vector3 endPos = stroke.points[targetPoint];
                float segmentStartTime = Time.time;

                while (Time.time < segmentStartTime + pointDuration)
                {
                    float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
                    Vector3 currentPos = Vector3.Lerp(startPos, endPos, segmentProgress);
                    lineRenderer.SetPosition(targetPoint, currentPos);
                    yield return null;
                }

                // Ensure point reaches exactly its target
                lineRenderer.SetPosition(targetPoint, endPos);
            }
        }
    }
}
