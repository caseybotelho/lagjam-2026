using System;
using UnityEngine;

public class InteractableProfessor : MonoBehaviour, IInteractable
{
    public static Action OnClickProfCine1;

    public void OnClickAction()
    {
        Debug.Log("PROFESSOR");
        OnClickProfCine1.Invoke();
    }
}
