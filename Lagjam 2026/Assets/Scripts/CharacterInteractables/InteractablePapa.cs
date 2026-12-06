using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractablePapa : MonoBehaviour, IInteractable
{
    [SerializeField] public VideoPlayer video;
    [SerializeField] public GameObject videoSystem;

    public static Action OnClickPapaCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        //if (_totalClicks == 0)
        //{
            Debug.Log("PAPA CINE 1");
            OnClickPapaCine1.Invoke();
            videoSystem.SetActive(true);
            video.gameObject.SetActive(true);
            video.Play();
            _totalClicks ++; 
        //}
    }
}
