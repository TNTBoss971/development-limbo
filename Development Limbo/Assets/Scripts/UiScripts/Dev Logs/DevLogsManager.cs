using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class DevLogsManager : MonoBehaviour
{
    // Inspector Variables
    [SerializeField] protected List<TextAsset> _devLogs = new List<TextAsset>();

    // Internal Variables
    private GameManager gameManager;
    private MainMenuManager mainMenuManager;
    private DataManager dataManager;
    private StateManager stateManager;

    // Lore Info
    public int loreLevelInteger = 0; // Very self explanatory. The greater the number, the more lore you get
    public int loreDifficulty = 3; // higher the number, the harder it is to get lore for the game

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GetComponent<GameManager>();
        mainMenuManager = GetComponent<MainMenuManager>();
        dataManager = GetComponent<DataManager>();
        stateManager = GetComponentInParent<StateManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void LoreKeyCalculator()
    {
        int pointsToLore = 10;
        if (gameManager.playerScore >= pointsToLore)
        {
            gameManager.playerScore-= pointsToLore;
            loreLevelInteger++;
            pointsToLore += loreDifficulty;
        }

        if (stateManager.currentState == StateManager.State.MainMenu)
        {
            loreLevelInteger = (int)(loreLevelInteger * dataManager.lastAccuracy);
            dataManager.lastScore += loreLevelInteger;
        }
    }

    
}
