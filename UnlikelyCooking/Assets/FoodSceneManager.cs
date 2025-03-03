using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodSceneManager : MonoBehaviour
{
    public UnityEvent finishEvent;
    public BlackbarManager blackBars;

    public void TookBite(float size)
    {
        blackBars.ExpandBars(size);
    }

    public void Finished()
    {
        finishEvent.Invoke();
    }
}
