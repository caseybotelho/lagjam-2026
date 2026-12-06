using UnityEngine;
using System;

public class InteractableTrashA2 : MonoBehaviour, IInteractable
{
    public static Action OnClickTrashA2Cine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("TRASH CINE 1");
            OnClickTrashA2Cine1.Invoke();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }

}
