using System;
using UnityEngine;

public class InteractableRoyal : MonoBehaviour, IInteractable
{
    public static Action OnClickRoyalCine1;

    public void OnClickAction()
    {
        Debug.Log("ROYAL");
        OnClickRoyalCine1.Invoke();
    }
}
