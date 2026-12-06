using UnityEngine;
using System;

public class InteractableCateringA3 : MonoBehaviour, IInteractable
{
    public static Action OnClickCateringA3Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("CATERING CINE 1");
            OnClickCateringA3Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
