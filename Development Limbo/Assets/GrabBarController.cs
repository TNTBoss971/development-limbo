using UnityEngine;
using UnityEngine.EventSystems;

public class GrabBarController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButton(0))
        {
            GetComponentInParent<WindowTransformController>().isGrabBarGrabbed = true;
        }
        else
        {
            GetComponentInParent<WindowTransformController>().isGrabBarGrabbed = false;
        }
    }
}
