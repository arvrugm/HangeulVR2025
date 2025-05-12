using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HangulDrawerWithGuidence : MonoBehaviour
{
    [System.Serializable]
    public class DirectionGuidance
    {
        public Vector3[] guidePoints;        // Path for guidance arrow
        public float arrowSize = 0.05f;      // Size of arrow head
        public Color guideColor = new Color(0.5f, 0.5f, 1f, 0.5f); // Light blue semi-transparent
        public float guideWidth = 0.005f;    // Width of guidance line (thinner than main stroke)
        public float fadeDelay = 0.5f;       // How long to wait before fading out
        public float fadeDuration = 0.5f;    // How long it takes to fade out
        public bool showBeforeStroke = true; // If true, shows and fades before the main stroke is drawn
    }

    [System.Serializable]
    public class Stroke
    {
        public Vector3[] points;
        public float drawDelay = 2f;
        public float drawDuration = 0.5f;
        public bool isCircle = false;
        public CircleData circleData;
        public DirectionGuidance directionGuidance; // New field for direction guidance
        public bool hasDirectionGuidance => directionGuidance != null &&
                                           directionGuidance.guidePoints != null &&
                                           directionGuidance.guidePoints.Length > 1;
    }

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

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DrawHangulCharacter());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator DrawHangulCharacter()
    {
        foreach (Stroke stroke in strokes)
        {
            // If stroke has direction guidance and it should show before the stroke
            if (stroke.hasDirectionGuidance && stroke.directionGuidance.showBeforeStroke)
            {
                // Draw the direction guidance first
                yield return StartCoroutine(DrawDirectionGuidance(stroke.directionGuidance));
            }

            // Wait for any specified delay before this stroke
            yield return new WaitForSeconds(stroke.drawDelay);

            // Create parallel tasks for guidance that shows during stroke drawing
            if (stroke.hasDirectionGuidance && !stroke.directionGuidance.showBeforeStroke)
            {
                StartCoroutine(DrawDirectionGuidance(stroke.directionGuidance));
            }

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

    IEnumerator DrawDirectionGuidance(DirectionGuidance guidance)
    {
        if (guidance.guidePoints.Length < 2)
            yield break;

        // Create a new GameObject for the guidance
        GameObject guideObj = new GameObject("Direction Guide");
        guideObj.transform.SetParent(transform);

        // Add a LineRenderer component for the guide path
        LineRenderer guideRenderer = guideObj.AddComponent<LineRenderer>();
        guideRenderer.startWidth = guidance.guideWidth;
        guideRenderer.endWidth = guidance.guideWidth;
        guideRenderer.numCornerVertices = 2;
        guideRenderer.numCapVertices = 2;
        guideRenderer.material = lineMaterial; // Using the same material as strokes
        guideRenderer.startColor = guidance.guideColor;
        guideRenderer.endColor = guidance.guideColor;

        // Create arrow at the end
        GameObject arrowObj = new GameObject("Direction Arrow");
        arrowObj.transform.SetParent(guideObj.transform);

        // Add LineRenderer for the arrow
        LineRenderer arrowRenderer = arrowObj.AddComponent<LineRenderer>();
        arrowRenderer.startWidth = guidance.guideWidth;
        arrowRenderer.endWidth = 0; // Make the tip of arrow pointed
        arrowRenderer.numCornerVertices = 2;
        arrowRenderer.numCapVertices = 2;
        arrowRenderer.material = lineMaterial;
        arrowRenderer.startColor = guidance.guideColor;
        arrowRenderer.endColor = guidance.guideColor;

        // Setup guide path
        guideRenderer.positionCount = guidance.guidePoints.Length;
        for (int i = 0; i < guidance.guidePoints.Length; i++)
        {
            guideRenderer.SetPosition(i, guidance.guidePoints[i]);
        }

        // Setup arrow direction
        if (guidance.guidePoints.Length >= 2)
        {
            // Get the last two points to determine direction
            Vector3 secondLastPoint = guidance.guidePoints[guidance.guidePoints.Length - 2];
            Vector3 lastPoint = guidance.guidePoints[guidance.guidePoints.Length - 1];
            Vector3 direction = (lastPoint - secondLastPoint).normalized;

            // Calculate perpendicular vector for arrow wings
            Vector3 perpendicular = new Vector3(-direction.y, direction.x, 0).normalized;

            // Create arrow head (3 points: base of arrow, left wing, right wing)
            arrowRenderer.positionCount = 3;
            arrowRenderer.SetPosition(0, lastPoint - direction * guidance.arrowSize * 0.5f); // Base of arrow
            arrowRenderer.SetPosition(1, lastPoint); // Tip of arrow
            arrowRenderer.SetPosition(2, lastPoint - direction * guidance.arrowSize * 0.5f
                                                 + perpendicular * guidance.arrowSize * 0.5f); // Wing
        }

        // Show the guidance for the specified duration
        yield return new WaitForSeconds(guidance.fadeDelay);

        // Animate fading out
        float fadeStartTime = Time.time;
        Color startColor = guidance.guideColor;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0); // Same color but transparent

        while (Time.time < fadeStartTime + guidance.fadeDuration)
        {
            float fadeProgress = (Time.time - fadeStartTime) / guidance.fadeDuration;
            Color currentColor = Color.Lerp(startColor, endColor, fadeProgress);

            guideRenderer.startColor = currentColor;
            guideRenderer.endColor = currentColor;
            arrowRenderer.startColor = currentColor;
            arrowRenderer.endColor = currentColor;

            yield return null;
        }

        // Destroy the guidance objects after fading
        Destroy(guideObj);
    }

    public Vector3[] GenerateCircleGuidancePoints(CircleData circleData, int numPoints = 8)
    {
        Vector3[] guidePoints = new Vector3[numPoints];

        // We'll use fewer points for guidance than for the actual circle
        float startRad = circleData.startAngle * Mathf.Deg2Rad;
        float endRad = circleData.endAngle * Mathf.Deg2Rad;
        float arcLength = endRad - startRad;

        // Generate simplified path for guidance
        for (int i = 0; i < numPoints; i++)
        {
            float angle = startRad + ((float)i / (numPoints - 1)) * arcLength;
            float x = Mathf.Sin(angle) * circleData.radiusX;
            float y = Mathf.Cos(angle) * circleData.radiusY;
            guidePoints[i] = circleData.center + new Vector3(x, y, 0);
        }

        return guidePoints;
    }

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
                yield return null;
            }

            // Ensure point reaches exactly its target
            lineRenderer.SetPosition(targetPoint, endPos);
        }
    }
}
