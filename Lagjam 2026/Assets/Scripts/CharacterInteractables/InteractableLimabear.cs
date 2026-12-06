using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableLimabear : MonoBehaviour, IInteractable
{
    [SerializeField] public VideoPlayer video1;
    [SerializeField] public VideoPlayer video2;
    [SerializeField] public VideoPlayer video3;
    [SerializeField] public GameObject videoSystem;
    [SerializeField] public bool detectiveID;
    [SerializeField] public bool scriptID;
    public static Action OnClickLimaCine1;
    public static Action OnClickLimaCine2;
    public static Action OnClickLimaCine3;

    private int _totalClicks = 0; 
    private bool _last = false; 


    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (!detectiveID && !scriptID)
        {
            Debug.Log("LIMA CINE 1");
            OnClickLimaCine1.Invoke();
            videoSystem.SetActive(true);
            video1.gameObject.SetActive(true);
            video1.Play();
            _totalClicks ++;  
        }
        if (detectiveID && !scriptID)
        {
            Debug.Log("LIMA CINE 2");
            OnClickLimaCine2.Invoke();
            videoSystem.SetActive(true);
            video2.gameObject.SetActive(true);
            video2.Play();
            _totalClicks ++;
            
        }
        if (detectiveID && scriptID)
        {
            Debug.Log("LIMA CINE 3");
            OnClickLimaCine3.Invoke();
            videoSystem.SetActive(true);
            video3.gameObject.SetActive(true);
            video3.Play();
            _totalClicks ++;   
            gameObject.SetActive(false);        
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
