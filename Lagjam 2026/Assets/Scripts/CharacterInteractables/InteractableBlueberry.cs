using System;
using UnityEngine;

public class InteractableBlueberry : MonoBehaviour, IInteractable
{
    public static Action OnClickBlueCine1;

    public void OnClickAction()
    {
        Debug.Log("BLUEBERRY");
        OnClickBlueCine1.Invoke();
    }
}
