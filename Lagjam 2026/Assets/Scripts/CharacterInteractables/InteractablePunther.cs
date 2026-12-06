using System;
using UnityEngine;

public class InteractablePunther : MonoBehaviour, IInteractable
{
    public static Action OnClickPuntherCine1;

    public void OnClickAction()
    {
        Debug.Log("PUNTHER");
        OnClickPuntherCine1.Invoke();
    }
}
