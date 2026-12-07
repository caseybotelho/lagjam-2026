using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableProfessor : MonoBehaviour, IInteractable
{
    [SerializeField] public VideoPlayer video;
    [SerializeField] public GameObject videoSystem;
    [SerializeField] public GameObject catwalk;
    [SerializeField] public GameObject catwalkInteract;

    public static Action OnClickProfCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("PROF CINE 1");
            OnClickProfCine1.Invoke();
            videoSystem.SetActive(true);
            video.gameObject.SetActive(true);
            video.Play();
            //make scaffolding active
            catwalk.SetActive(true);
            catwalkInteract.SetActive(true);
            _totalClicks ++;
            gameObject.SetActive(false);        
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
