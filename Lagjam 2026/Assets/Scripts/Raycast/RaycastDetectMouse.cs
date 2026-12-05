using UnityEngine;

public class RaycastDetectMouse : MonoBehaviour
{
    public Camera TargetCamera;

    void Update()
    {
        //Needs to use new input system
        Vector3 mousePosition = Input.mousePosition;
        Ray ray = TargetCamera.ScreenPointToRay(mousePosition);
        RaycastHit raycastHit;

        bool isHit = Physics.Raycast(ray, out raycastHit);

        if (isHit)
        {
            Debug.Log(raycastHit.transform.name);
            raycastHit.transform.GetComponent<MeshRenderer>().material.color = Color.red;
        }
        else
        {
            Debug.Log("we diddn't hit nothin");
        }
    }
}
