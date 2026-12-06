using System;
using UnityEngine;

public class InteractableVenessa : MonoBehaviour, IInteractable
{
    public static Action OnClickVenessaCine1;

    public void OnClickAction()
    {
        Debug.Log("VENESSA");
        OnClickVenessaCine1.Invoke();
    }
}
