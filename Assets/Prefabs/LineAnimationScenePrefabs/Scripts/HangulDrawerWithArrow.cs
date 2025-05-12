using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HangulDrawerWithArrow : MonoBehaviour
{
    [System.Serializable]

    public class Stroke
    {
        public Vector3[] points;
        public float drawDuration = 0.5f;
        public float drawDelay = 2f; // Time to wait before drawing this stroke
        public GameObject arrowPrefab;
        public bool isCircle = false; // Flag to indicate if this stroke is a circle/arc
        public CircleData circleData; // Only used if isCircle is true
    }
    public Vector3 arrowRotationOffset = new Vector3(0, 90, 0);
    [System.Serializable]
    public class CircleData
    {
        public Vector3 center = Vector3.zero;
        // public float radius = 0.2f;      // For perfect circles
        public float radiusX = 0.2f;     // Horizontal radius for ovals
        public float radiusY = 0.3f;     // Vertical radius for ovals
        public float startAngle = 0f;    // In degrees
        public float endAngle = 360f;    // In degrees
        public int segments = 36;
        // public bool isOval = false;
    }

    public List<Stroke> strokes = new List<Stroke>();

    public Color lineColor = Color.black;
    public float lineWidth = 0.01f;
    public Material lineMaterial;
    public int cornerVertices = 2;
    public int endCapVertices = 2;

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

            if (stroke.isCircle)
            {
                // Call circle-specific drawing function
                yield return StartCoroutine(DrawCircleStroke(stroke));
            }
            else
            {
                // Call line-specific drawing function
                yield return StartCoroutine(DrawLineStroke(stroke));
            }
        }
    }

    // Draw a circle stroke
    // Draw a circle stroke
    IEnumerator DrawCircleStroke(Stroke stroke)
    {
        // Create a new GameObject for this stroke
        GameObject strokeObj = new GameObject("Circle Stroke");
        strokeObj.transform.SetParent(transform);

        // Add a LineRenderer component
        LineRenderer lineRenderer = strokeObj.AddComponent<LineRenderer>();
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.numCornerVertices = Mathf.Max(4, cornerVertices); // More corners for smoother circles
        lineRenderer.numCapVertices = endCapVertices;
        lineRenderer.material = lineMaterial;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        // Generate the circle/oval points
        CircleData circleData = stroke.circleData;
        int segments = circleData.segments;

        // Convert angles to radians
        float startRad = circleData.startAngle * Mathf.Deg2Rad;
        float endRad = circleData.endAngle * Mathf.Deg2Rad;
        float arcLength = endRad - startRad;

        // Generate all the points for the circle or oval
        Vector3[] shapePoints = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float angle = startRad + ((float)i / segments) * arcLength;
            float x, y;


            // Calculate oval/ellipse points
            x = Mathf.Sin(angle) * circleData.radiusX;
            y = Mathf.Cos(angle) * circleData.radiusY;



            shapePoints[i] = circleData.center + new Vector3(x, y, 0);
        }

        // IMPORTANT: Set loop to false during animation
        lineRenderer.loop = false;

        // Start with only 2 points visible
        lineRenderer.positionCount = 2;

        // Set the first two points initially
        Vector3 firstPoint = shapePoints[0];
        lineRenderer.SetPosition(0, firstPoint);
        lineRenderer.SetPosition(1, firstPoint); // Start with both at the same position

        // Animate the drawing segment by segment
        float pointDuration = stroke.drawDuration / segments;

        // Animate the first segment
        float segmentStartTime = Time.time;

        while (Time.time < segmentStartTime + pointDuration)
        {
            float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
            Vector3 currentPos = Vector3.Lerp(shapePoints[0], shapePoints[1], segmentProgress);
            lineRenderer.SetPosition(1, currentPos);
            yield return null;
        }

        // Ensure point reaches exactly its target
        lineRenderer.SetPosition(1, shapePoints[1]);

        // Now animate the remaining segments
        for (int targetPoint = 2; targetPoint <= segments; targetPoint++)
        {
            // Increase the position count to reveal the next segment
            lineRenderer.positionCount = targetPoint + 1;

            // Set the new point initially at the same position as the previous point
            lineRenderer.SetPosition(targetPoint, shapePoints[targetPoint - 1]);

            segmentStartTime = Time.time;

            while (Time.time < segmentStartTime + pointDuration)
            {
                float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
                Vector3 startPos = shapePoints[targetPoint - 1];
                Vector3 endPos = shapePoints[targetPoint];
                Vector3 currentPos = Vector3.Lerp(startPos, endPos, segmentProgress);
                lineRenderer.SetPosition(targetPoint, currentPos);
                yield return null;
            }

            // Ensure point reaches exactly its target
            lineRenderer.SetPosition(targetPoint, shapePoints[targetPoint]);
        }

        // Only after all points are drawn, close the loop for full circles/ovals
        if (Mathf.Approximately(circleData.endAngle - circleData.startAngle, 360f))
        {
            // For a smooth connection, match the first and last points exactly
            lineRenderer.SetPosition(segments, shapePoints[0]);
            yield return new WaitForSeconds(0.05f); // Small delay
            lineRenderer.loop = true;
        }
    }

    // Draw a line stroke
    IEnumerator DrawLineStroke(Stroke stroke)
    {
        // Create a new GameObject for this stroke
        GameObject strokeObj = new GameObject("Line Stroke");
        strokeObj.transform.SetParent(transform);

        // Add a LineRenderer component
        LineRenderer lineRenderer = strokeObj.AddComponent<LineRenderer>();
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.numCornerVertices = cornerVertices;
        lineRenderer.numCapVertices = endCapVertices;
        lineRenderer.material = lineMaterial;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        GameObject arrow = Instantiate(stroke.arrowPrefab);
        arrow.transform.SetParent(strokeObj.transform);
        arrow.transform.localScale = Vector3.one;
        GameObject arrowPivot = new GameObject("Arrow Pivot");
        arrowPivot.transform.SetParent(strokeObj.transform);
        arrow.transform.SetParent(arrowPivot.transform);
        Vector3 arrowLocalOffset = new Vector3(-0.4f, 0, 1); // Adjust based on arrow size
        arrow.transform.localPosition = arrowLocalOffset;


        // Setup animation
        lineRenderer.positionCount = stroke.points.Length;

        // Set initial positions (all at the first point)
        for (int i = 0; i < stroke.points.Length; i++)
        {
            lineRenderer.SetPosition(i, stroke.points[0]);
        }

        // Animate the line point by point
        float startTime = Time.time;
        float pointDuration = stroke.drawDuration / (stroke.points.Length - 1);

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
                if (targetPoint == stroke.points.Length - 1) // Only for the final segment
                {
                    // Position the pivot exactly at the line's end point
                    arrowPivot.transform.position = currentPos;

                    // Set rotation based on line direction
                    Vector3 direction = (endPos - startPos).normalized;
                    if (direction != Vector3.zero)
                    {
                        arrowPivot.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.LookRotation(new Vector3(0, 270, 0));
                    }

                    // Scale as needed
                    // arrow.transform.localScale = Vector3.one * segmentProgress;
                    //                 // Position arrow at current position
                    //                 arrow.transform.position = currentPos + new Vector3(0.2f, 0, 0);

                    //                 // Calculate direction vector
                    //                 Vector3 direction = (endPos - startPos).normalized;

                    //                 // Set arrow rotation to match line direction
                    //                 if (direction != Vector3.zero)
                    //                 {
                    //                     arrow.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.LookRotation(new Vector3(0, 90, 0));
                    //                     // Quaternion baseRotation = Quaternion.LookRotation(direction);

                    //                     // // Apply your custom offset rotation
                    //                     // arrow.transform.rotation = baseRotation * Quaternion.Euler(arrowRotationOffset);
                    //                 }

                    // Scale up arrow as the line draws

                }
                yield return null;
            }

            // Ensure point reaches exactly its target
            lineRenderer.SetPosition(targetPoint, endPos);
            if (targetPoint == stroke.points.Length - 1)
            {
                arrow.transform.position = endPos;
                Vector3 finalDirection = (endPos - stroke.points[targetPoint - 1]).normalized;
                if (finalDirection != Vector3.zero)
                {
                    arrow.transform.rotation = Quaternion.LookRotation(finalDirection);
                }
                arrow.transform.localScale = Vector3.zero; // Full size
            }
        }
    }
}
