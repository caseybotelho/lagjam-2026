using System;
using UnityEngine;

public class InteractablePapa : MonoBehaviour, IInteractable
{
    public static Action OnClickPapaCine1;

    public void OnClickAction()
    {
        Debug.Log("PAPA");
        OnClickPapaCine1.Invoke();
    }
}
