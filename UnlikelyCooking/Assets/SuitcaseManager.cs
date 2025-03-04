using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuitcaseManager : MonoBehaviour
{
    private int nextSpriteOrder = 15;
    private static SuitcaseManager _instance;
    public static SuitcaseManager Instance { get { return _instance; } }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    public int GetNextSortingOrder()
    {
        nextSpriteOrder++;
        return nextSpriteOrder;
    }
}
