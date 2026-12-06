using System;
using UnityEngine;

public class InteractableDetectiveA2 : MonoBehaviour, IInteractable
{
    public static Action OnClickDetectA2Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("DETECT CINE 1");
            OnClickDetectA2Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
