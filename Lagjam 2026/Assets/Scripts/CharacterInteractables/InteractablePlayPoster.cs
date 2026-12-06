using System;
using UnityEngine;

public class InteractablePlayPoster : MonoBehaviour, IInteractable
{
    public static Action OnClickPosterCine1;

    public void OnClickAction()
    {
        Debug.Log("POSTER");
        OnClickPosterCine1.Invoke();
    }
}
