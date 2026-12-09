using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class WindowTransformController : MonoBehaviour
{
    public RectTransform tiedWindowTransform;
    public bool isGrabBarGrabbed;
    public Vector2 currentMousePositon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        currentMousePositon = new Vector2((Input.mousePosition.x - 960 +48)/10, (Input.mousePosition.y - 720+37)/100- GetComponent<RectTransform>().sizeDelta.y/2);
        tiedWindowTransform.localPosition = transform.localPosition;
        tiedWindowTransform.sizeDelta = GetComponent<RectTransform>().sizeDelta;
        if (isGrabBarGrabbed)
        {
            transform.localPosition = currentMousePositon;
        }
    }
}
