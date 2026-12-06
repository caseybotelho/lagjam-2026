using System;
using UnityEditor.Rendering;
using UnityEngine.Video;
using UnityEngine;

public class InteractableLimabear : MonoBehaviour, IInteractable
{
    public static Action OnClickLimaCine1;
    private int _totalClicks = 0; 
    [SerializeField] public VideoPlayer video;

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("LIMA CINE 1");
            OnClickLimaCine1.Invoke();
            video.Play();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
