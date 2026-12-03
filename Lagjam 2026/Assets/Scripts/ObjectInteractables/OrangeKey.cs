using UnityEngine;
using DG.Tweening;

public class OrangeKey : MonoBehaviour
{
    void Start()
    {
        InteractableKey.OnClickShake += KeySaysFoundMe;
        
    }

    void OnDisable()
    {
        InteractableKey.OnClickShake -= KeySaysFoundMe;
    }

    private void KeySaysFoundMe()
    {
        transform.DOMoveY(5,2);
    }

}
