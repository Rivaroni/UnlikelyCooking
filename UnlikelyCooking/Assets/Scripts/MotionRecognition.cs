using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionRecognition : MonoBehaviour
{
    public MotionDetection detectionType;

    private int minPoints = 2;
    private int maxPoints = 20;

    private List<Vector2> points = new List<Vector2>();
    private List<Vector2> centeredPoints = new List<Vector2>();
    private List<float> pointsTimers = new List<float>();
    private bool isDrawing;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    public void Update()
    {
        Vector2 mouseWorldPoint = cam.ScreenToWorldPoint(Input.mousePosition);
        if(Input.GetMouseButtonDown(0))
        {
            isDrawing = true;
            AddPoint(mouseWorldPoint);
        }

        if(Input.GetMouseButtonUp(0))
        {
            isDrawing = false;
            ClearPoints();
        }

        if(Input.GetMouseButton(0))
        {
            if(Vector2.Distance(points[points.Count - 1], mouseWorldPoint) > detectionType.minPointDistance)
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
        bool detectedMotion = detectionType.DetectMotion(centeredPoints);
        Debug.Log(detectedMotion);
    }

    private void AddPoint(Vector2 position)
    {
        points.Add(position);
        pointsTimers.Add(detectionType.pointRemovalTime);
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
