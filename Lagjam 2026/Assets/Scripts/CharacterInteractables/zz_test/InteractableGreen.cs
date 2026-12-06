using System;
using UnityEngine;

public class InteractableGreen : MonoBehaviour, IInteractable
{
    public static Action OnClickGreenCine1;
    public static Action OnClickGreenCine2;
    
    private int _totalClicks = 0; 

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("GREEN CINE 1");
            OnClickGreenCine1.Invoke();
            _totalClicks ++;
        }
        else if (_totalClicks == 1)
        {
            Debug.Log("GREEN CINE 2");
            OnClickGreenCine2.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
