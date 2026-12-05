using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] bool freezeXZAxis = true;
    [SerializeField] public Camera TargetCamera;

    void Update()
    {
        if (freezeXZAxis)
        {
            transform.rotation = Quaternion.Euler(0f, TargetCamera.transform.rotation.eulerAngles.y, 0f);        
        }
        else
        {
            transform.rotation = TargetCamera.transform.rotation;    
        }
    }
}
