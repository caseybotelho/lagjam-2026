using UnityEngine;
using System;

public class InteractableCatwalk : MonoBehaviour, IInteractable
{
    public static Action OnClickShake;

    public void OnClickAction()
    {
        Debug.Log("Catwalk Shake");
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
