using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionRecognition : MonoBehaviour
{
    public MotionShape motionShape;

    private int minPoints = 2;
    private int maxPoints = 20;

    private List<Vector2> points = new List<Vector2>();
    private List<Vector2> centeredPoints = new List<Vector2>();
    private List<float> pointsTimers = new List<float>();
    private bool isDrawing;
    private bool isMinSize;

    private Camera cam;
    private bool motionDetected;

    private void Start()
    {
        cam = Camera.main;
    }

    public void BeginDetection()
    {
        Vector2 mouseWorldPoint = cam.ScreenToWorldPoint(Input.mousePosition);
        isDrawing = true;
        AddPoint(mouseWorldPoint);
    }

    public void EndDetection()
    {
        motionDetected = false;
        isDrawing = false;
        ClearPoints();
    }

    public void Update()
    {
        if(isDrawing)
        {
            Vector2 mouseWorldPoint = cam.ScreenToWorldPoint(Input.mousePosition);
            if (Vector2.Distance(points[points.Count - 1], mouseWorldPoint) > motionShape.minPointDistance)
            {
                AddPoint(mouseWorldPoint);
                if (points.Count > maxPoints)
                    RemovePoint();

                CenterList();
                DetectMotion();
            }

            for (int i = 0; i < pointsTimers.Count; i++)
            {
                pointsTimers[i] -= Time.deltaTime;
            }

            if (pointsTimers[0] <= 0 && points.Count > minPoints)
            {
                RemovePoint();
            }
        }
    }

    private void DetectMotion()
    {
        motionDetected = motionShape.DetectMotion(centeredPoints);
    }

    public bool IsMotionDetected()
    {
        if (!isMinSize)
            return false;

        Debug.Log(motionDetected);
        return motionDetected;
    }

    private void AddPoint(Vector2 position)
    {
        points.Add(position);
        pointsTimers.Add(motionShape.pointRemovalTime);
    }

    private void RemovePoint()
    {
        points.RemoveAt(0);
        pointsTimers.RemoveAt(0);
    }

    private void ClearPoints()
    {
        points.Clear();
        pointsTimers.Clear();
        centeredPoints.Clear();
    }

    public void CenterList()
    {
        Bounds bounds = new Bounds(points[0], Vector2.zero);
        for (int i = 1; i < points.Count; i++)
        {
            bounds.Encapsulate(points[i]);
        }

        isMinSize = bounds.size.x > motionShape.minShapeSize.x && bounds.size.y > motionShape.minShapeSize.y;

        centeredPoints = new List<Vector2>(points);
        for (int i = 0; i < points.Count; i++)
        {
            centeredPoints[i] -= (Vector2)bounds.center;
        }
    }

    private void OnDrawGizmos()
    {
        if(centeredPoints != null && centeredPoints.Count > 0)
        {
            for (int i = 0; i < centeredPoints.Count; i++)
            {
                Gizmos.DrawWireSphere(centeredPoints[i], 0.25f);
            }
        }
    }
}
