using System;
using UnityEngine;

public class InteractableMikeBath : MonoBehaviour, IInteractable
{
    public static Action OnClickMikeCine1;

    public void OnClickAction()
    {
        Debug.Log("MIKEBATH");
        OnClickMikeCine1.Invoke();
    }
}
