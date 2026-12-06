using System;
using UnityEngine;

public class InteractableDetective : MonoBehaviour, IInteractable
{
    [SerializeField] public InteractableLimabear LimaGate;
    public static Action OnClickDetectCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("DETECT CINE 1");
            OnClickDetectCine1.Invoke();
            _totalClicks ++;
            LimaGate.detectiveID = true;  
            gameObject.SetActive(false);        
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
