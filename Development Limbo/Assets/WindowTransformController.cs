using TreeEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class WindowTransformController : MonoBehaviour
{
    public RectTransform tiedWindowTransform;
    public bool isGrabBarGrabbed;
    public bool hasBeenGrabbed; // for finding if this was the first frame it was grabbed.
    public float xOffset;
    public Vector2 actualMousePosition;
    public Vector2 currentMousePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        var mousePos = Input.mousePosition;
        mousePos.z = 10.0f;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos) - transform.parent.position;
        actualMousePosition = new Vector2(mousePos.x + 0.24f, mousePos.y + 0.19f) * 100 / 3.92f;
        currentMousePosition = new Vector2(actualMousePosition.x, actualMousePosition.y - 48);
        tiedWindowTransform.localPosition = transform.localPosition;
        tiedWindowTransform.sizeDelta = GetComponent<RectTransform>().sizeDelta;
        if (isGrabBarGrabbed)
        {
            if (!hasBeenGrabbed)
            {
                xOffset = transform.localPosition.x - actualMousePosition.x;
            }
            transform.localPosition = currentMousePosition + new Vector2(xOffset, 0);
            hasBeenGrabbed = true;
        } else
        {
            hasBeenGrabbed = false;
        }
    }
}
