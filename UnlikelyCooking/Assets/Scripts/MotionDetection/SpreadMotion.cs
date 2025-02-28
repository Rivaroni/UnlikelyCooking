using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSpreadMotion", menuName = "Cooking/Motion/SpreadMotion")]
public class SpreadMotion : MotionShape
{
    public float minSimilarity;
    //public float minSize;

    public override bool DetectMotion(List<Vector2> centeredPoints)
    {
        //Bounds bounds = new Bounds(centeredPoints[0], Vector3.zero);
        Vector2 lastDir = (centeredPoints[1] - centeredPoints[0]).normalized;
        for (int i = 2; i < centeredPoints.Count; i++)
        {
            //bounds.Encapsulate(centeredPoints[i]);
            Vector2 newDir = (centeredPoints[i] - centeredPoints[i - 1]).normalized;
            if (Mathf.Abs(Vector2.Dot(newDir, lastDir)) < minSimilarity)
                return false;

            lastDir = newDir;
        }

        //if (bounds.size.magnitude < minSize)
        //    return false;

        return true;
    }
}
