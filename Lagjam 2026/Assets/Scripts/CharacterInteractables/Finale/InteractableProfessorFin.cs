using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableProfessorFin : MonoBehaviour, IInteractable
{
    public static Action OnClickProfFinCine1;
    private int _totalClicks = 0; 
    [SerializeField] public VideoPlayer video;

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("PROF CINE 1");
            OnClickProfFinCine1.Invoke();
            video.Play();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
