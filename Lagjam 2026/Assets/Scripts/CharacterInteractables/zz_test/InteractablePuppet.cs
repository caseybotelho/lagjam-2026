using System;
using UnityEngine;

public class InteractablePuppet : MonoBehaviour, IInteractable
{
    public static Action OnClickPuppetSummonsThing;

    private int _totalClicks = 0; 
    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("PINK CLICK WORKS!");
            OnClickPuppetSummonsThing.Invoke();
            _totalClicks ++;
        }
        else 
        {
            Debug.Log("PINK I got nothin to say to you");
            ///_totalClicks ++;
            
        }
    }
}
