using System;
using UnityEngine;

public class InteractablePunther : MonoBehaviour, IInteractable
{
    public static Action OnClickPuntherCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("PUNTHER CINE 1");
            OnClickPuntherCine1.Invoke();
            gameObject.SetActive(false);       
            _totalClicks ++;
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
