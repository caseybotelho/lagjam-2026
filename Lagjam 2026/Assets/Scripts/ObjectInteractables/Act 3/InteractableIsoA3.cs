using UnityEngine;
using System;

public class InteractableIsoA3 : MonoBehaviour, IInteractable
{
    public static Action OnClickIsoA3Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("ISO CINE 1");
            OnClickIsoA3Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
