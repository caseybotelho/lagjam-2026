using UnityEngine;
using System;


public class InteractableKey : MonoBehaviour, IInteractable
{
    public static Action OnClickShake;

    public void OnClickAction()
    {
        Debug.Log("Key Shake");
        OnClickShake.Invoke();
    }

    void Start()
    {
        InteractablesManager.AddToInteractablesEvent(transform);
    }

    void OnDisable()
    {
        InteractablesManager.RemoveFromInteractablesEvent(transform);
    }

}
