using System;
using UnityEngine;

public class InteractableMikeBathFin : MonoBehaviour, IInteractable
{
    public static Action OnClickMikeFinCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("MIKE CINE 1");
            OnClickMikeFinCine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
