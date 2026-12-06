using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableRoyal : MonoBehaviour, IInteractable
{
    [SerializeField] public VideoPlayer video;
    [SerializeField] public GameObject videoSystem;

    public static Action OnClickRoyalCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("ROYAL CINE 1");
            OnClickRoyalCine1.Invoke();
            videoSystem.SetActive(true);
            video.gameObject.SetActive(true);
            video.Play();
            _totalClicks ++;
            gameObject.SetActive(false);        

            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
