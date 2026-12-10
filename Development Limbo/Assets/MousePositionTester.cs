using UnityEngine;
using UnityEngine.EventSystems;

public class MousePositionTester : MonoBehaviour
{
    public bool currentHoverState;
    public bool lastHoverState;
    public Vector2 max;
    public Vector2 min;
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

        currentHoverState = EventSystem.current.IsPointerOverGameObject();
        if (!currentHoverState && currentHoverState!=lastHoverState)
        {
            if (mousePos.y < 0 && mousePos.y < min.y)
            {
                min = new Vector2(min.x, mousePos.y);
            }
            if (mousePos.y > 0 && mousePos.y > max.y)
            {
                max = new Vector2(max.x, mousePos.y);
            }
            if (mousePos.x < 0 && mousePos.x < min.x)
            {
                min = new Vector2(mousePos.x, min.y);
            }
            if (mousePos.x > 0 && mousePos.x > max.x)
            {
                max = new Vector2(mousePos.x, max.y);
            }
        }

        lastHoverState = currentHoverState;
    }
}
