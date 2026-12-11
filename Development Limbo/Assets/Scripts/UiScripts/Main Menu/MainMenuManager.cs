using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    // Inspector Assigned Variables
    [Header("Fade Variables")]
    [SerializeField] protected Image fadeBg = null;
    [SerializeField] protected float fadeSpeed = 1.5f;

    [Header("Manager Variables")]
    private StateManager stateManager;
    private GameManager gameManager;
    public WindowManager windowManager;


    [Header("Window Reference Variables")]
    [SerializeField] protected GameObject _resolutionWindow = null;
    [SerializeField] protected GameObject creditsWindow = null;
    [SerializeField] protected GameObject devLogWindow = null;
    [SerializeField] protected GameObject settingsWindow = null;

    [Header("Other Important Variable References")]
    [SerializeField] protected GameObject buttonCanvas = null; // the physics colliders for the buttons still stay on even after game started. we can't let that happen.

    // private variables
    private bool buttonsActive = false;
    public GameObject resolutionWindow
    {
        // most likely will be used for the game scene manager for updating the scores.
        get { return _resolutionWindow; }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        //resolutionWindow.SetActive(false);

        // make it interactable
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        // the Fade Panel Must be oaque at Start
        fadeBg.color = new Color(0f, 0f, 0f, 1f);

        // make the game fade in at opening. More Streamlined...
        StartCoroutine(FadeIn(true, fadeSpeed));

        windowManager = GetComponentInChildren<WindowManager>();
        gameManager = transform.parent.GetComponentInChildren<GameManager>();
        stateManager = GetComponentInParent<StateManager>();
    }

    protected void Update()
    {
        // this section is designed to hide ans show the button canvas so that the player does not accidentally press the quit button mid game. That would be really bahd.
        if (stateManager.currentState == StateManager.State.MainMenu && !buttonsActive)
        {
            buttonCanvas.SetActive(true);
            buttonsActive = true;
        }
        else
        {
            if (stateManager.currentState != StateManager.State.MainMenu && buttonsActive)
            {
                buttonCanvas.SetActive(false);
                buttonsActive = false;
            }
        }
    }

    IEnumerator FadeIn(bool fadeIn, float speed)
    {
        /*
        // initializes all values
        Color targetColor = fadeIn ? new Color(0f, 0f, 0f, 0f) : new Color(0f, 0f, 0f, 1f);
        Color startColor = fadeIn ? new Color(0f, 0f, 0f, 1f) : new Color(0f, 0f, 0f, 0f);

        float timing = 0.0f;

        while (timing <= fadeSpeed)
        {
            // Loop runs until target color is reached.
            fadeBg.color = Color.Lerp(startColor, targetColor, timing / speed);

            // Increment timing by the time passed since last frame.
            timing += Time.deltaTime;
        }
        */
        {
            yield return null;
        }
    /*
        // just as an extra precaution
        fadeBg.color = targetColor;
    */
    } 

    // resets the Gameplay scene so that we can start over again with a fresh game.
    private void SetupGameScene()
    {
        gameManager.playerLives = 5;
        gameManager.playerAccuracy = 0;
        gameManager.playerStreak = 0;
    }


    // Button Functions: These call Button is pressed. Sets up stage for fade.
    public void NewGame()
    {
        // Starts the game and loads a new scene.

        // Can't have the player goofing off and crashing the game.
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // call the coroutine to fade out the screen and load the new scene.
        StartCoroutine(FadeIn(false, fadeSpeed));

        // we wait for the Fade to pass, then we start new scene.
        Invoke ("LoadGame", fadeSpeed);
    }


    public void Quit()
    {
        // Starts the game and loads a new scene.

        // Can't have the player goofing off and crashing the game.
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // call the coroutine to fade out the screen and load the new scene.
        StartCoroutine(FadeIn(false, fadeSpeed));

        // we wait for the Fade to pass, then we start new scene.
        Invoke("QuitGame", fadeSpeed);
    }

    // Button Functions: These are called after the fade is complete. Loads the new scene.


    public void LoadGame()
    {
        // Loads the new scene after the fade out is complete.
        // Sets up gameplay scene
        SetupGameScene();
        stateManager.ActivateState(StateManager.State.Gameplay);
    }

    public void ShowCredits()
    {
        // checks of the window manager and credit window are assigned. if not then we're screwed
        if (windowManager == null || creditsWindow == null) return;

        windowManager.OpenWindow(creditsWindow);
    }

    public void ShowDevLogs()
    {
        // checks of the window manager and credit window are assigned. if not then we're screwed
        if (windowManager == null || devLogWindow == null) return;

        windowManager.OpenWindow(devLogWindow);
    }

    public void ShowSettings()
    {
        // checks of the window manager and credit window are assigned. if not then we're screwed
        if (windowManager == null || settingsWindow == null) return;
        Debug.Log("HaiiI!!");
        windowManager.OpenWindow(settingsWindow);
    }

    public void CloseWindow()
    {
        windowManager.CloseWindow();
    }


    public void QuitGame()
    {
        // Quits the game after the fade out is complete.
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

    }
}
