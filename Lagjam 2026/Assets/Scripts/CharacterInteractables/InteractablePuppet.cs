using System;
using UnityEngine;

public class InteractablePuppet : MonoBehaviour, IInteractable
{
    public static Action OnClickPuppetSummonsThing;

    public void OnClickAction()
    {
        Debug.Log("CLICK WORKS!");
        OnClickPuppetSummonsThing.Invoke();
    }
}
