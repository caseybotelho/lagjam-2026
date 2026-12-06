using System;
using UnityEngine.Video;
using UnityEngine;

public class InteractableBlueberry : MonoBehaviour, IInteractable
{
    [SerializeField] public bool bloodySword;
    //[SerializeField] public VideoPlayer video;
    public static Action OnClickBlueCine1;
    public static Action OnClickBlueCine2;

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (!bloodySword)
        {
            Debug.Log("BLUE CINE 1");
            OnClickBlueCine1.Invoke();
        }
        if (bloodySword)
        {
            Debug.Log("BLUE CINE 2");
            OnClickBlueCine2.Invoke();
            gameObject.SetActive(false);        
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
