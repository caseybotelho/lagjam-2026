using System;
using UnityEngine;

public class InteractableProfessor : MonoBehaviour, IInteractable
{
    public static Action OnClickProfCine1;

    public void OnClickAction()
    {
        Debug.Log("PERSIMMON FARTS");
        OnClickProfCine1.Invoke();
    }
}
