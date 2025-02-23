using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCircleMotion", menuName = "Cooking/Motion/CircleMotion")]
public class CircleMotion : MotionShape
{
    public float minDirectionSimilarity;
    public float maxDeviation;

    public override bool DetectMotion(List<Vector2> centeredPoints)
    {
        if (centeredPoints.Count < 5)
            return false;

        Vector2 lastDir = (centeredPoints[1] - centeredPoints[0]).normalized;
        for (int i = 2; i < centeredPoints.Count; i++)
        {
            Vector2 newDir = (centeredPoints[i] - centeredPoints[i - 1]).normalized;
            if (Vector2.Dot(newDir, lastDir) < minDirectionSimilarity)
                return false;

            lastDir = newDir;
        }

        float averageRadius = 0;
        float[] radiusValues = new float[centeredPoints.Count];
        for (int i = 0; i < centeredPoints.Count; i++)
        {
            radiusValues[i] = centeredPoints[i].magnitude;
            averageRadius += radiusValues[i];
        }

        averageRadius /= radiusValues.Length;

        float averageDeviation = 0;
        for (int i = 0; i < radiusValues.Length; i++)
        {
            averageDeviation += Mathf.Pow(radiusValues[i] - averageRadius, 2);
        }

        averageDeviation = Mathf.Sqrt(averageDeviation);
        if (averageDeviation > maxDeviation)
            return false;

        return true;
    }
}
