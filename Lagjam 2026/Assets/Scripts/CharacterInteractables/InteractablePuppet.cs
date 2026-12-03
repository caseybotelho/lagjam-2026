using UnityEngine;

public class InteractablePuppet : MonoBehaviour, IInteractable
{
    public void OnClickAction()
    {
        Debug.Log("CLICK WORKS!");
    }

    void OnEnable()
    {
        InteractablesManager.AddToInteractablesEvent.Invoke(transform);
    }

    void OnDisable()
    {
        InteractablesManager.RemoveFromInteractablesEvent.Invoke(transform);
    }

}
