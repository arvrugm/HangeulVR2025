using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// public class Stroke
// {
//     public Vector3[] points;
//     public float drawDuration = 0.5f;
//     public float drawDelay = 2f;
//     public bool isCircle = false;
//     public CircleData circleData;
// }
// public class CircleData
// {
//     public Vector3 center = Vector3.zero;
//     public float radiusX = 0.2f;
//     public float radiusY = 0.3f;
//     public float startAngle = 0f;
//     public float endAngle = 360f;
//     public int segments = 36;
// }
public class HangulDrawerWithGuidence : MonoBehaviour
{



    public List<Stroke> strokes = new List<Stroke>();

    public Color lineColor = Color.black;
    public float lineWidth = 0.01f;
    public Material lineMaterial;
    public int cornerVertices = 2;
    public int endCapVertices = 2;

    // Arrow properties
    public GameObject arrowPrefab; // Assign in inspector or it will be created
    private GameObject currentArrow;
    public float arrowSize = 0.1f;
    public Color arrowColor = Color.red;

    // void Start()
    // {
    //     // Create arrow if not assigned
    //     EnsureArrowPrefab();
    //     StartCoroutine(DrawHangulCharacter());
    // }

    public void ClearAllStrokes()
    {
        // Find all Line Stroke and Circle Stroke objects
        Transform[] allChildren = transform.GetComponentsInChildren<Transform>();

        foreach (Transform child in allChildren)
        {
            // Check if this is a stroke object (by name or tag)
            if (child != transform && // Don't destroy the parent
                (child.name.Contains("Line Stroke") || child.name.Contains("Circle Stroke") || child.name.Contains("Curve Stroke")))
            {
                Destroy(child.gameObject);
            }
        }

        // Also ensure any existing arrow is destroyed
        DestroyArrow();

        // Log for debugging
        Debug.Log("All previous strokes cleared");
    }


    public void PlayHanguel(List<Stroke> strokesParams, System.Action onComplete = null)
    {
        ClearAllStrokes();
        strokes = strokesParams;
        EnsureArrowPrefab();
        StartCoroutine(DrawHangulCharacter(onComplete));

    }

    public void TestPlayHanguel()
    {

        List<Stroke> myStrokes = new List<Stroke>()
        {

        };



        ClearAllStrokes();
        strokes = CreateVowel_RE();
        EnsureArrowPrefab();
        StartCoroutine(DrawHangulCharacter());
    }

    List<Stroke> Konsonan_Silent()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
         new Stroke()
        {

            drawDuration = 2f,
            drawDelay = .3f,
            isCircle = true,
            circleData = new CircleData(){
                center = new Vector3(0,1, 3.2f),
                radiusX = 0.29f,
                radiusY = 0.28f,
                startAngle = 0f,
                endAngle = 360f,
                segments = 36,
            }
        }
        };
        return listStroke;
    }



    List<Stroke> CreateVowel_RE()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
           new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.075f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        },
            new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.075f, 3.2f), new Vector3(0.285f, 1.075f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .2f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.075f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .2f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }

       };
        return listStroke;
    }



    private void EnsureArrowPrefab()
    {
        if (arrowPrefab == null)
        {
            // Create a simple visible arrow
            GameObject arrow = new GameObject("ArrowPrefab");

            // Add a visible sprite renderer with a triangle shape
            SpriteRenderer spriteRenderer = arrow.AddComponent<SpriteRenderer>();

            // Create a simple triangle texture
            Texture2D texture = new Texture2D(32, 32);
            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    // Create a triangle shape
                    bool isInTriangle = (x > y) && (x + y < texture.width);
                    texture.SetPixel(x, y, isInTriangle ? arrowColor : Color.clear);
                }
            }
            texture.Apply();

            // Create a sprite from the texture
            Sprite arrowSprite = Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.25f, 0.5f) // Pivot point at 1/4 from left, centered vertically
            );

            spriteRenderer.sprite = arrowSprite;
            spriteRenderer.sortingOrder = 5; // Make sure it's visible above other elements

            // Save as prefab
            arrowPrefab = arrow;
            arrowPrefab.SetActive(false); // Deactivate until needed
        }
    }

    private IEnumerator DrawHangulCharacter(System.Action onComplete = null)
    {
        foreach (Stroke stroke in strokes)
        {
            yield return new WaitForSeconds(stroke.drawDelay);

            if (stroke.isCircle)
            {
                yield return StartCoroutine(DrawCircleStroke(stroke));
            }
            else if (stroke.isCurve)
            {
                yield return StartCoroutine(DrawCurveStroke(stroke));
            }
            else
            {
                yield return StartCoroutine(DrawLineStroke(stroke));
            }
        }

        onComplete?.Invoke();
    }

    private IEnumerator DrawCurveStroke(Stroke stroke)
    {
        // Create arrow if it doesn't exist
        CreateDrawingArrow();

        // Create a new GameObject for this stroke
        GameObject strokeObj = new GameObject("Curve Stroke");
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

        CurveData curveData = stroke.curveData;
        int segments = curveData.segments;

        // Generate curve points using Bezier formula
        Vector3[] curvePoints = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;

            if (curveData.isQuadratic)
            {
                // Quadratic Bezier (2 control points: start, control, end)
                curvePoints[i] = CalculateQuadraticBezier(t, curveData.startPoint, curveData.controlPoint1, curveData.endPoint);
            }
            else
            {
                // Cubic Bezier (4 control points: start, control1, control2, end)
                curvePoints[i] = CalculateCubicBezier(t, curveData.startPoint, curveData.controlPoint1, curveData.controlPoint2, curveData.endPoint);
            }
        }

        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, curvePoints[0]);
        lineRenderer.SetPosition(1, curvePoints[0]);

        // Place arrow at starting point
        UpdateArrowPosition(curvePoints[0], curvePoints[1] - curvePoints[0]);

        float pointDuration = stroke.drawDuration / segments;

        // Animate each segment
        for (int targetPoint = 1; targetPoint <= segments; targetPoint++)
        {
            lineRenderer.positionCount = targetPoint + 1;
            lineRenderer.SetPosition(targetPoint, curvePoints[targetPoint - 1]);

            float segmentStartTime = Time.time;

            while (Time.time < segmentStartTime + pointDuration)
            {
                float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
                Vector3 startPos = curvePoints[targetPoint - 1];
                Vector3 endPos = curvePoints[targetPoint];
                Vector3 currentPos = Vector3.Lerp(startPos, endPos, segmentProgress);
                lineRenderer.SetPosition(targetPoint, currentPos);

                // Update arrow position and rotation
                Vector3 direction = endPos - startPos;
                UpdateArrowPosition(currentPos, direction);

                yield return null;
            }

            lineRenderer.SetPosition(targetPoint, curvePoints[targetPoint]);
        }

        // Remove arrow at end of drawing
        DestroyArrow();
    }
    private Vector3 CalculateQuadraticBezier(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        return u * u * p0 + 2 * u * t * p1 + t * t * p2;
    }

    private Vector3 CalculateCubicBezier(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float u = 1 - t;
        return u * u * u * p0 + 3 * u * u * t * p1 + 3 * u * t * t * p2 + t * t * t * p3;
    }


    // Draw a circle stroke
    private IEnumerator DrawCircleStroke(Stroke stroke)
    {
        // Create arrow if it doesn't exist
        CreateDrawingArrow();

        // Create a new GameObject for this stroke
        GameObject strokeObj = new GameObject("Circle Stroke");
        strokeObj.transform.SetParent(transform);

        // Add a LineRenderer component
        LineRenderer lineRenderer = strokeObj.AddComponent<LineRenderer>();
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.numCornerVertices = Mathf.Max(4, cornerVertices);
        lineRenderer.numCapVertices = endCapVertices;
        lineRenderer.material = lineMaterial;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        // Generate the circle/oval points
        CircleData circleData = stroke.circleData;
        int segments = circleData.segments;

        float startRad = circleData.startAngle * Mathf.Deg2Rad;
        float endRad = circleData.endAngle * Mathf.Deg2Rad;
        float arcLength = endRad - startRad;

        Vector3[] shapePoints = new Vector3[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float angle = startRad + ((float)i / segments) * arcLength;
            float x = Mathf.Sin(angle) * circleData.radiusX;
            float y = Mathf.Cos(angle) * circleData.radiusY;

            shapePoints[i] = circleData.center + new Vector3(x, y, 0);
        }

        lineRenderer.loop = false;
        lineRenderer.positionCount = 2;

        Vector3 firstPoint = shapePoints[0];
        lineRenderer.SetPosition(0, firstPoint);
        lineRenderer.SetPosition(1, firstPoint);

        // Place arrow at starting point
        UpdateArrowPosition(firstPoint, shapePoints[1] - firstPoint);

        float pointDuration = stroke.drawDuration / segments;

        // Animate the first segment
        float segmentStartTime = Time.time;
        while (Time.time < segmentStartTime + pointDuration)
        {
            float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
            Vector3 currentPos = Vector3.Lerp(shapePoints[0], shapePoints[1], segmentProgress);
            lineRenderer.SetPosition(1, currentPos);

            // Update arrow position and rotation
            UpdateArrowPosition(currentPos, shapePoints[1] - shapePoints[0]);

            yield return null;
        }

        lineRenderer.SetPosition(1, shapePoints[1]);

        // Now animate the remaining segments
        for (int targetPoint = 2; targetPoint <= segments; targetPoint++)
        {
            lineRenderer.positionCount = targetPoint + 1;
            lineRenderer.SetPosition(targetPoint, shapePoints[targetPoint - 1]);

            segmentStartTime = Time.time;

            while (Time.time < segmentStartTime + pointDuration)
            {
                float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
                Vector3 startPos = shapePoints[targetPoint - 1];
                Vector3 endPos = shapePoints[targetPoint];
                Vector3 currentPos = Vector3.Lerp(startPos, endPos, segmentProgress);
                lineRenderer.SetPosition(targetPoint, currentPos);

                // Update arrow position and rotation
                UpdateArrowPosition(currentPos, endPos - startPos);

                yield return null;
            }

            lineRenderer.SetPosition(targetPoint, shapePoints[targetPoint]);
        }

        // Remove arrow at end of drawing
        DestroyArrow();

        if (Mathf.Approximately(circleData.endAngle - circleData.startAngle, 360f))
        {
            lineRenderer.SetPosition(segments, shapePoints[0]);
            yield return new WaitForSeconds(0.05f);
            lineRenderer.loop = true;
        }
    }

    // Draw a line stroke
    private IEnumerator DrawLineStroke(Stroke stroke)
    {
        // Create arrow if it doesn't exist
        CreateDrawingArrow();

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

        lineRenderer.positionCount = stroke.points.Length;

        // Set initial positions (all at the first point)
        for (int i = 0; i < stroke.points.Length; i++)
        {
            lineRenderer.SetPosition(i, stroke.points[0]);
        }

        // Place arrow at starting point with proper rotation
        if (stroke.points.Length > 1)
        {
            UpdateArrowPosition(stroke.points[0], stroke.points[1] - stroke.points[0]);
        }

        float pointDuration = stroke.drawDuration / (stroke.points.Length - 1);

        for (int targetPoint = 1; targetPoint < stroke.points.Length; targetPoint++)
        {
            Vector3 startPos = stroke.points[targetPoint - 1];
            Vector3 endPos = stroke.points[targetPoint];
            Vector3 direction = endPos - startPos;
            float segmentStartTime = Time.time;

            while (Time.time < segmentStartTime + pointDuration)
            {
                float segmentProgress = (Time.time - segmentStartTime) / pointDuration;
                Vector3 currentPos = Vector3.Lerp(startPos, endPos, segmentProgress);
                lineRenderer.SetPosition(targetPoint, currentPos);

                // Update arrow position and rotation
                UpdateArrowPosition(currentPos, direction);

                yield return null;
            }

            lineRenderer.SetPosition(targetPoint, endPos);
        }

        // Remove arrow at end of drawing
        DestroyArrow();
    }

    // Create the arrow that will follow the drawing point
    void CreateDrawingArrow()
    {
        // Remove any existing arrow
        DestroyArrow();

        // Create a new instance of the arrow
        currentArrow = Instantiate(arrowPrefab, transform);
        currentArrow.SetActive(true);

        // Make sure it's visible and properly sized
        currentArrow.transform.localScale = Vector3.one * arrowSize;

        // Ensure it has high sorting order if using 2D sprites
        SpriteRenderer sr = currentArrow.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingOrder = 10;
        }

        Debug.Log("Arrow created: " + (currentArrow != null));
    }

    // Remove the arrow
    private void DestroyArrow()
    {
        if (currentArrow != null)
        {
            Destroy(currentArrow);
            currentArrow = null;
        }
    }

    // Update the arrow position and rotation
    private void UpdateArrowPosition(Vector3 position, Vector3 direction)
    {
        if (currentArrow != null)
        {
            // Set position
            // currentArrow.transform.position = position + new Vector3(0.1f, 0.1f, 0.1f);

            // Set rotation
            if (direction != Vector3.zero)
            {
                // Normalize the direction vector
                Vector3 normalizedDirection = direction.normalized;

                // Calculate perpendicular vector (90 degrees to the direction)
                // In 2D, the perpendicular is simply (-y, x)
                Vector3 perpendicularDirection = new Vector3(-normalizedDirection.y, normalizedDirection.x, 0).normalized;

                // Parameters for positioning adjustments
                float forwardOffset = 0.1f;  // How far ahead/behind the arrow is (+ is ahead, - is behind)
                float sideShift = 0.0515f;      // How far to the side the arrow is (+ is right, - is left)

                // Calculate final position with both offsets
                Vector3 offsetPosition = position
                                       + (normalizedDirection * forwardOffset)  // Forward/backward offset
                                       + (perpendicularDirection * sideShift);  // Side shift

                // Set the final position
                currentArrow.transform.position = offsetPosition;
                // Calculate angle in degrees from direction vector
                // float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                currentArrow.transform.rotation = Quaternion.Euler(0, 0, angle + 270f);
            }

            // Debugging
            Debug.Log("Arrow updated: Position=" + position + ", Rotation=" + currentArrow.transform.rotation.eulerAngles);
        }
        else
        {
            Debug.LogWarning("Arrow is null when trying to update position");
        }
    }
}
