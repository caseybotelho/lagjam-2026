using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableBlueberry : MonoBehaviour, IInteractable
{
    //[SerializeField] public VideoPlayer video;
    public static Action OnClickBlueCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("BLUE CINE 1");
            OnClickBlueCine1.Invoke();
            //video.Play();
            _totalClicks ++;
        }
        if (_totalClicks == 0)
        {
            Debug.Log("BLUE CINE 2");
            //OnClickBlueCine1.Invoke();
            //video.Play();
            _totalClicks ++;
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
