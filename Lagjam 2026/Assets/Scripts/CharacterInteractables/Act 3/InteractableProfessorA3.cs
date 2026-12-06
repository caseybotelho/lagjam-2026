using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableProfessorA3 : MonoBehaviour, IInteractable
{
    public static Action OnClickProfA3Cine1;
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
            OnClickProfA3Cine1.Invoke();
            video.Play();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
