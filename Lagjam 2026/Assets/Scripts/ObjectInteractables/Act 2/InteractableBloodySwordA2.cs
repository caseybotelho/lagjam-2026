using UnityEngine;
using System;

public class InteractableBloodySwordA2 : MonoBehaviour, IInteractable
{
    public static Action OnClickBloodA2Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("BLOOD CINE 1");
            OnClickBloodA2Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
