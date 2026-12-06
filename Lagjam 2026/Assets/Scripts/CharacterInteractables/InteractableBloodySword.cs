using System;
using UnityEngine;

public class InteractableBloodySword : MonoBehaviour, IInteractable
{
    public static Action OnClickBloodCine1;

    public void OnClickAction()
    {
        Debug.Log("BLOODYSWORD");
        OnClickBloodCine1.Invoke();
    }
}
