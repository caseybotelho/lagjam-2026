using System;
using UnityEngine;

public class InteractableBloodySword : MonoBehaviour, IInteractable
{
    [SerializeField] public InteractableBlueberry BlueGate;
    public static Action OnClickBloodCine1;
    private int _totalClicks = 0; 

    public void Start()
    {
        
    }

    public void OnClickAction()
    {
        if (_totalClicks == 0)
        {
            Debug.Log("BLOOD CINE 1");
            OnClickBloodCine1.Invoke();
            BlueGate.bloodySword = true;
            _totalClicks ++;
            gameObject.SetActive(false);        
        }
        else
        {
            Debug.Log("I don't have anything else to say to you");
        }
    }
}
