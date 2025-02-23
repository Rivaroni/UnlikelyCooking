using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLineMotion", menuName = "Cooking/Motion/LineMotion")]
public class LineMotion : MotionShape
{
    public Vector2 lineType;
    public float requiredSimilarity; // 1 being exact and -1 being opposite

    public override bool DetectMotion(List<Vector2> centeredPoints)
    {
        Vector2 averageVector = Vector2.zero;
        for (int i = 1; i < centeredPoints.Count; i++)
        {
            averageVector += (centeredPoints[i] - centeredPoints[i - 1]).normalized;
        }

        averageVector.Normalize();

        if(Vector2.Dot(averageVector, lineType) < requiredSimilarity)
            return false;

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
