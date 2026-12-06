using System;
using UnityEngine;

public class InteractableScript : MonoBehaviour, IInteractable
{
    [SerializeField] public InteractableLimabear LimaGate;
    public static Action OnClickScriptCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("SCRIPT CINE 1");
            OnClickScriptCine1.Invoke();
            LimaGate.scriptID = true;          
            gameObject.SetActive(false);       
            _totalClicks ++;
            
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
