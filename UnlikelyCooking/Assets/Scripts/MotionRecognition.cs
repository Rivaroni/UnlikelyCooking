using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionRecognition : MonoBehaviour
{
    public float minPointDistance;
    public float pointRemovalTime;
    private List<Vector2> points = new List<Vector2>();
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
            if(Vector2.Distance(points[points.Count - 1], mouseWorldPoint) > minPointDistance)
            {
                AddPoint(mouseWorldPoint);
            }

            for (int i = 0; i < pointsTimers.Count; i++)
            {
                pointsTimers[0] -= Time.deltaTime;
            }

            if (pointsTimers[0] <= 0)
            {
                RemovePoint();
            }
        }
    }

    private void AddPoint(Vector2 position)
    {
        points.Add(position);
        pointsTimers.Add(pointRemovalTime);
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
    }

    private void OnDrawGizmos()
    {
        if(points != null && points.Count > 0)
        {
            for (int i = 0; i < points.Count; i++)
            {
                Gizmos.DrawWireSphere(points[i], 0.25f);
            }
        }
    }
}
