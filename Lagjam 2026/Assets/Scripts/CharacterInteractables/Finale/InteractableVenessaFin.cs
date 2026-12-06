using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableVenessaFin : MonoBehaviour, IInteractable
{
    public static Action OnClickVenessaFinCine1;
    private int _totalClicks = 0; 
    [SerializeField] public VideoPlayer video;

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("VENESSA CINE 1");
            OnClickVenessaFinCine1.Invoke();
            video.Play();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
