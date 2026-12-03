using UnityEngine;

public class InteractableItemActivation : MonoBehaviour
{
    void OnEnable()
    {
        InteractablesManager.AddToInteractablesEvent.Invoke(transform);
    }

    void OnDisable()
    {
        InteractablesManager.RemoveFromInteractablesEvent.Invoke(transform);
    }
}
