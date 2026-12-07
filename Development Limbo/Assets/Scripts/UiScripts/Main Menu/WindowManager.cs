using UnityEngine;

public class WindowManager : MonoBehaviour
{
    [SerializeField] protected GameObject windowCloseButton = null;
    [SerializeField] protected GameObject windowHeader = null; // prefab for the window to be spawned.
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenWindow(GameObject windowObject)
    {
        windowObject.SetActive(true);
    }

    public void CloseWindow(GameObject windowObject)
    {
        if (windowCloseButton)
        {
            windowObject.SetActive(false);
        }
    }
}
