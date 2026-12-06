using System;
using UnityEngine;

public class InteractableCatwalk : MonoBehaviour, IInteractable
{
    public static Action OnClickCatCine1;

    public void OnClickAction()
    {
        Debug.Log("CATWALK");
        OnClickCatCine1.Invoke();
    }
}
