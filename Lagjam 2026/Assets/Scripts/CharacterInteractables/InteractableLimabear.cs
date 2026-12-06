using System;
using UnityEngine;

public class InteractableLimabear : MonoBehaviour, IInteractable
{
    public static Action OnClickLimaCine1;

    public void OnClickAction()
    {
        Debug.Log("LIMABEAR");
        OnClickLimaCine1.Invoke();
    }
}
