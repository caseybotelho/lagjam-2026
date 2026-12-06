using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableBlueberryFin : MonoBehaviour, IInteractable
{
    public static Action OnClickBlueFinCine1;
    private int _totalClicks = 0; 
    [SerializeField] public VideoPlayer video;

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("BLUE CINE 1");
            OnClickBlueFinCine1.Invoke();
            video.Play();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
