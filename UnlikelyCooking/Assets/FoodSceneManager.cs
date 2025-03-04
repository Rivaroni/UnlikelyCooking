using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FoodSceneManager : MonoBehaviour
{
    public float timer;
    public UnityEvent finishEvent;
    public UnityEvent timedFinishedEvent;
    public BlackbarManager blackBars;

    public void TookBite(float size)
    {
        blackBars.ExpandBars(size);
    }

    public void Finished()
    {
        finishEvent.Invoke();
        Invoke("FinishedThing", timer);
    }

    private void FinishedThing()
    {
        timedFinishedEvent.Invoke();
        GameHandler.Instance.GoToNextLevel();
    }
}
