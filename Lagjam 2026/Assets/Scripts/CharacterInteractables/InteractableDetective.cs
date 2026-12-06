using System;
using UnityEngine;

public class InteractableDetective : MonoBehaviour, IInteractable
{
    public static Action OnClickDetectiveCine1;

    public void OnClickAction()
    {
        Debug.Log("DETECTIVE");
        OnClickDetectiveCine1.Invoke();
    }
}
