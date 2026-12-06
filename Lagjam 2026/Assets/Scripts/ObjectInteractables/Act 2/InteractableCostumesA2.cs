using UnityEngine;
using System;

public class InteractableCostumesA2 : MonoBehaviour, IInteractable
{
    public static Action OnClickCostumesA2Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("COSTUMES CINE 1");
            OnClickCostumesA2Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
