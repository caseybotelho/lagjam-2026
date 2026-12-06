using UnityEngine;
using System;

public class InteractableCatwalk : MonoBehaviour, IInteractable
{
    public static Action OnClickCatwalkCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("CATWALK CINE 1");
            OnClickCatwalkCine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
