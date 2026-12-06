using UnityEngine;
using System;

public class InteractableCarA3 : MonoBehaviour, IInteractable
{
    public static Action OnClickCarA3Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("CAR CINE 1");
            OnClickCarA3Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
