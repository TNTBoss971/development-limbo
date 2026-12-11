using UnityEngine;

public class WindowManager : MonoBehaviour
{
    [SerializeField] protected GameObject windowCloseButton = null;
    [SerializeField] protected GameObject windowHeader = null; // prefab for the window to be spawned.
    public GameObject activeWindow;
    private WindowTransformController windowTransformController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        windowTransformController = FindAnyObjectByType<WindowTransformController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenWindow(GameObject windowObject)
    {
        if (activeWindow != null)
        {
            activeWindow.SetActive(false);
        }
        windowObject.SetActive(true);
        activeWindow = windowObject;
        windowTransformController.tiedWindowTransform = windowObject.GetComponent<RectTransform>();
        windowTransformController.transform.localPosition = Vector2.zero;
    }

    public void CloseWindow()
    {
        if (activeWindow != null)
        {
            activeWindow.SetActive(false);
            activeWindow = null;
        }
    }
}
