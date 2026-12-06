using System;
using UnityEditor.Rendering;
using UnityEngine.Video;
using UnityEngine;

public class InteractableRoyalA2 : MonoBehaviour, IInteractable
{
    public static Action OnClickRoyalA2Cine1;
    private int _totalClicks = 0; 
    [SerializeField] public VideoPlayer video;

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("ROYAL CINE 1");
            OnClickRoyalA2Cine1.Invoke();
            video.Play();
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
