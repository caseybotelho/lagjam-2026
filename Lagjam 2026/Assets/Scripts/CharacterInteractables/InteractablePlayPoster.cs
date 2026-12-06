using System;
using UnityEngine;

public class InteractablePlayPoster : MonoBehaviour, IInteractable
{
    public static Action OnClickPosterCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("POSTER CINE 1");
            OnClickPosterCine1.Invoke();
            gameObject.SetActive(false);       
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
