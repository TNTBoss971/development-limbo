using UnityEngine;

public class StateManager : MonoBehaviour
{
    public enum State
    {
        None,
        MainMenu,
        Gameplay,
        Results
    }

    public State currentState;

    private GameManager gameManager;
    private DataManager dataManager;
    private MainMenuManager mainMenuManager;
    private WindowManager windowManager;

    public LayerMask gameplayLayers;
    public LayerMask mainMenuLayers;
    public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GetComponentInChildren<GameManager>();
        dataManager = GetComponentInChildren<DataManager>();
        mainMenuManager = GetComponentInChildren<MainMenuManager>();
        windowManager = GetComponentInChildren<WindowManager>();

        if (currentState == State.Gameplay)
        {
            gameManager.StartGame();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (currentState == State.MainMenu)
        {
            cam.cullingMask = mainMenuLayers;
        }
        if (currentState == State.Gameplay)
        {
            cam.cullingMask = gameplayLayers;
        }
    }


    [ContextMenu("Enter Gameplay State")]
    public void DebugEnterGameplayAction()
    {
        ActivateState(State.Gameplay);
    }
    [ContextMenu("Enter Main Menu State")]
    public void DebugEnterMainMenuAction()
    {
        ActivateState(State.MainMenu);
    }
    [ContextMenu("Test Resolution 100")]
    public void DebugEnterTestResolutionAction()
    {
        dataManager.lastScore = 100;
        dataManager.lastAccuracy = 1;

        // calculate lore level
        dataManager.Calculate(DataManager.CallableCalculations.LoreLevel);

        // open the resolution screen
        windowManager.OpenWindow(mainMenuManager.resolutionWindow);
    }

    public void ActivateState(State targetState)
    {
        if (targetState == State.Gameplay)
        {
            Debug.Log("Game Started");
            gameManager.StartGame();
        }
        // if transitioning from Gameplay to main menu
        if (targetState == State.MainMenu && currentState == State.Gameplay)
        {
            // calculate lore level
            dataManager.Calculate(DataManager.CallableCalculations.LoreLevel);

            // open the resolution screen
            windowManager.OpenWindow(mainMenuManager.resolutionWindow);
        }
        currentState = targetState;
    }
}
