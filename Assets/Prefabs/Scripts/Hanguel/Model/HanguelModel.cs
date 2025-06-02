using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Vector3Data
{
    public float x;
    public float y;
    public float z;

    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
}

[System.Serializable]
public class ImageSizeData
{
    public int x;
    public int y;
}

[System.Serializable]
public class CircleDataJson
{
    public Vector3Data center;
    public float radiusX;
    public float radiusY;
    public float startAngle;
    public float endAngle;
    public int segments;

    public CircleData ToCircleData()
    {
        if (center == null) return null;

        return new CircleData()
        {
            center = center.ToVector3(),
            radiusX = radiusX,
            radiusY = radiusY,
            startAngle = startAngle,
            endAngle = endAngle,
            segments = segments
        };
    }
}

[System.Serializable]
public class StrokeJson
{
    public Vector3Data[] points;
    public float drawDuration;
    public float drawDelay;
    public bool isCircle;
    public CircleDataJson circleData;

    public Stroke ToStroke()
    {
        Stroke stroke = new Stroke()
        {
            drawDuration = drawDuration,
            drawDelay = drawDelay,
            isCircle = isCircle
        };

        if (points != null && points.Length > 0)
        {
            Vector3[] vector3Points = new Vector3[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                vector3Points[i] = points[i].ToVector3();
            }
            stroke.points = vector3Points;
        }

        if (circleData != null)
        {
            stroke.circleData = circleData.ToCircleData();
        }

        return stroke;
    }
}

[System.Serializable]
public class HangulDataJson
{
    public string hangulWord;
    public string soundPath;
    public string imagePath;
    public bool isLearned;
    public int coinBonus;
    public ImageSizeData imageSize;
    public StrokeJson[] strokes;

    public HangulData ToHangulData()
    {
        HangulData hangulData = new HangulData(
            hangulWord,
            soundPath,
            imagePath,
            coinBonus
        );

        hangulData.isLearned = isLearned;

        List<Stroke> strokeList = new List<Stroke>();
        if (strokes != null)
        {
            foreach (StrokeJson strokeJson in strokes)
            {
                strokeList.Add(strokeJson.ToStroke());
            }
        }
        hangulData.strokes = strokeList;

        return hangulData;
    }
}

[System.Serializable]
public class HangulCharactersRoot
{
    public HangulDataJson[] characters;
}