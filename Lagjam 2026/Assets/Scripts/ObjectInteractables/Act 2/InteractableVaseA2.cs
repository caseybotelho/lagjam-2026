using UnityEngine;
using System;

public class InteractableVaseA2 : MonoBehaviour, IInteractable
{
    public static Action OnClickVaseA2Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("VASE CINE 1");
            OnClickVaseA2Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
