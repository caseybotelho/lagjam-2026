using System;
using UnityEngine;

public class InteractableScript : MonoBehaviour, IInteractable
{
    public static Action OnClickScriptCine1;

    public void OnClickAction()
    {
        Debug.Log("SCRIPT");
        OnClickScriptCine1.Invoke();
    }
}
