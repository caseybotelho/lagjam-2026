using System;
using UnityEngine;

public class InteractableMikeBathA3 : MonoBehaviour, IInteractable
{
    public static Action OnClickMikeA3Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("MIKE CINE 1");
            OnClickMikeA3Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
