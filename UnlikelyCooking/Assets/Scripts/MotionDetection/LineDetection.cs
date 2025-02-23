using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MotionDetection", menuName = "Cooking/Motion")]
public class LineDetection : MotionDetection
{
    public override bool DetectMotion(List<Vector2> centeredPoints)
    {
        Vector2 averageVector = Vector2.zero;
        for (int i = 1; i < centeredPoints.Count; i++)
        {
            averageVector += (centeredPoints[i] - centeredPoints[i - 1]).normalized;
        }

        averageVector.Normalize();

        for (int i = 1; i < centeredPoints.Count; i++)
        {
            Vector2 newVector = (centeredPoints[i] - centeredPoints[i - 1]).normalized;
            if (Vector2.Dot(newVector, averageVector) < 0.5f)
            {
                return false;
            }
        }

        return true;
    }
}
