using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableVenessa : MonoBehaviour, IInteractable
{
    [SerializeField] public VideoPlayer video;
    [SerializeField] public GameObject videoSystem;

    public static Action OnClickVenessaCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("VENESSA CINE 1");
            OnClickVenessaCine1.Invoke();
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
