using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableLimabear : MonoBehaviour, IInteractable
{
    [SerializeField] public VideoPlayer video1;
    [SerializeField] public VideoPlayer video2;
    [SerializeField] public VideoPlayer video3;
    [SerializeField] public GameObject videoSystem;
    public static Action OnClickLimaCine1;
    public static Action OnClickLimaCine2;
    public static Action OnClickLimaCine3;

    private int _totalClicks = 0; 


    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("LIMA CINE 1");
            OnClickLimaCine1.Invoke();
            videoSystem.SetActive(true);
            video1.gameObject.SetActive(true);
            video1.Play();
            _totalClicks ++;  
        }
        if (_totalClicks == 1)
        {
            Debug.Log("LIMA CINE 2");
            OnClickLimaCine2.Invoke();
            videoSystem.SetActive(true);
            video2.gameObject.SetActive(true);
            video2.Play();
            _totalClicks ++;
            
        }
        if (_totalClicks == 2)
        {
            Debug.Log("LIMA CINE 3");
            OnClickLimaCine3.Invoke();
            videoSystem.SetActive(true);
            video3.gameObject.SetActive(true);
            video3.Play();
            _totalClicks ++;    
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
