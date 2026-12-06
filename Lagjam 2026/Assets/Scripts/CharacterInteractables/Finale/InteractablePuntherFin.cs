using System;
using UnityEngine;

public class InteractablePuntherFin : MonoBehaviour, IInteractable
{
    public static Action OnClickPuntherFinCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("PUNTHER CINE 1");
            OnClickPuntherFinCine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
