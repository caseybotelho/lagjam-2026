using System;
using UnityEngine;

public class InteractableBloodySword : MonoBehaviour, IInteractable
{
    public static Action OnClickBloodCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("BLOOD CINE 1");
            OnClickBloodCine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
