using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Rendering;
using UnityEngine.Rendering.UI;
public class GameManager : MonoBehaviour
{
    [Header("Prior Game Info")]
    public int startingLives;
    public int startingMaxShields;

    [Header("MASTER CONTROL")]
    public bool isGameActive;
    public StateManager stateManager;

    [Header("Player Info")]
    public int playerLives; // stores how many misses the player has left
    public int playerScore = 0; // stores player score
    public float playerAccuracy;
    private int playerHits;
    private int playerMisses;
    public int playerStreak; // input streak

    // shields
    public int playerMaxShields; // max number of shields to limit regen
    public int playerShields; // number of current shields

    public float shieldRegenTime; // the time stamp at which a shield regens
    public float shieldRegenLength; // how long it takes to regen a shield in seconds

    [Header("Input Objects Info")]
    public GameObject targetedInput; // always the first object in inputObjectQueue

    [Header("\"Drifting Point\" Logic")]
    public float pointX;
    public float pointY;
    public Vector2 targetVector;
    public float targetTime; // not an AMOUNT of time but rather a POINT in time
    public float gameStartTime; // helps track how long gameplay has been running

    public GameObject keyLayoutObject;
    public KeyObjectData[] keyObjectDatas;
    public float distanceScaleExponent;
    public float distanceCutoff;


    [Header("Scene Objects")]
    public GameObject focusIndicator; // tells the player which input is first in queue

    [Header("Managers")]
    private MainMenuManager mainMenuManager;
    private InputObjectManager inputObjectManager;
    public ColorManager colorManager;
    private DataManager dataManager;

    [Header("Prefabs")]

    [Header("Input Actions")]
    public InputAction attackAction;

    [Header("TEMPORARY")]
    //temporary 
    public string[] tempKeys;

    // enums
    public enum PlayerValue {None,Lives,Score,Shields};
    public enum ParticleEffect {None,InputObjectDestroyed,IncorrectInput};


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputObjectManager = GetComponentInChildren<InputObjectManager>();
        stateManager = GetComponentInParent<StateManager>();
        mainMenuManager = GetComponentInParent<MainMenuManager>();
        dataManager = transform.parent.GetComponentInChildren<DataManager>();

        // define input actions
        attackAction = InputSystem.actions.FindAction("AttackInput");
        attackAction.performed += AttackPerformed;

        // setup the layout with QWERTY
        SetupLayout("QWERTY");


        gameStartTime = Time.time;
        PickRandomTarget();
    }

    /*
    START:
	    PICK_RANDOM_TARGET


    FIXED_UPDATE:
	    
    */


    // Update is called once per frame
    void Update()
    {
        if (stateManager.currentState == StateManager.State.Gameplay)
        {
            // if the queue has an item in it, set the target input to the first item
            if (inputObjectManager.targetedInput)
            {
                targetedInput = inputObjectManager.targetedInput;
                // set the focus indicator to the same position as the target
                focusIndicator.transform.position = targetedInput.transform.position;
            }
            else
            {
                // move the focus indicator far away so it doesn't show up on screen
                focusIndicator.transform.position = new Vector2(100, 100);
            }

            AccuracyLogic();
            ShieldLogic();
            LoreKey();
        }
    }


    public void AccuracyLogic()
    {
        /*
         * This function's purpose is simply to calculate the player's current accuracy
         * 
         */
        playerAccuracy = (float)playerHits / (playerHits + playerMisses);
    }

    public void ShieldLogic()
    {
        if (playerShields < playerMaxShields)
        {
            if (shieldRegenTime <= Time.time)
            {
                shieldRegenTime = Time.time + shieldRegenLength;
                AlterPlayerValue(PlayerValue.Shields, 1);
            }
        }
    }

    void FixedUpdate()
    {
        PointMovement();   
    }

    public void AttackPerformed(InputAction.CallbackContext context)
    {
        // will be a list of all keys pressed
        List<string> keysPressed = new List<string>();
        // check if there is an active keyboard
        if (Keyboard.current != null) 
        {
            // for all keys pressed this frame
            foreach (var control in Keyboard.current.allControls)
            {
                // set a temporary key variable and check whether it was pressed this frame
                if (control is KeyControl key && key.wasPressedThisFrame)
                {
                    // add the display name of the key, as that is all we need, to the list
                    keysPressed.Add(key.displayName);
                }
            }
            // this bit of code exist to confirm in the console the keys were pressed
            // as of 10/12/2026, I'm not deleting this becuase it might be helpful later
            // and I don't really wanna redo this lol
            string tempString = "";
            foreach (var key in keysPressed)
            {
                tempString = tempString + key;
            }
            Debug.Log(tempString);
        }

        // exit the function; this function can sometimes trigger when a key is release but another is still held
        // when that happens, keyPressed is empty, so it'll be useless to let the function continue
        // besides we don't want to register released keys, only pressed ones.
        if (keysPressed.Count == 0)
        {
            return;
        }
        
        // now that it has all keys pressed this frame, the next step is to iterate through it and compare it the inputObjectQueue
        foreach (var key in keysPressed)
        {
            // get the targetedInput's controller, as that is what we will need the most
            InputObjectController targetedController = targetedInput.GetComponent<InputObjectController>();
            if (targetedController.assignedKey == key)
            {
                // play a fun particle!! (THIS IS A JUICE HOUSEHOLD!!!)
                CreateParticleEffect(ParticleEffect.InputObjectDestroyed, targetedInput.transform);
                // swap color scheme
                colorManager.ColorSwap();
                // Lmao idiot dies to a key press (Destory the targetedInput)
                Destroy(targetedInput);
                // alter all relevent values
                playerHits++;
                playerStreak++;
                shieldRegenTime -= 1f; // reduce the time for shield regen by 1 second
                // play all relevent effects;
                AlterPlayerValue(PlayerValue.Score, 1);

                
                inputObjectManager.ShiftQueue();
            }
            else
            {
                // player messed up, so let's punish them!!!

                // maybe change the color pallet to red/some other hostile color?

                CreateParticleEffect(ParticleEffect.IncorrectInput, targetedInput.transform);

                // if the player has no more shields left
                if (playerShields == 0)
                {
                    // lower thier lives by one
                    AlterPlayerValue(PlayerValue.Lives, -1);
                }
                else
                {
                    // take away one of their sheilds
                    AlterPlayerValue(PlayerValue.Shields, -1);
                }
                playerMisses++;
            }
        }
    }

    public void LoreKey() // Responsiblke for taking the score and then LORIFYING it
    {
        /*
        // If the number is divisible by the lore difficulty, then it just increases by one

        // if divisible, then increase lore level integer by one, else do nothing
        if ((playerScore%_loreDifficulty==0) && playerScore != 0 && playerScore != _lastScore)
        {
            _loreLevelInteger++;

            Debug.Log(_loreLevelInteger);
        }
        _lastScore = playerScore;
        */

        /*
        int pointsToLore = 10;
        if (playerScore >= pointsToLore)
        {
            playerScore-= pointsToLore;
            _loreLevelInteger++;
            pointsToLore += scaleValue;
        }
        */

    }

    public string PickKey()
    {
        /*
        Returns a key as a string
        */

        float selectedNum = Random.Range(0f, 1f);
        float totalProbabilty = 0f;
        // for each key, see if it was chosen
        foreach (KeyObjectData keyInfo in keyObjectDatas)
        {
            if (keyInfo.isIncluded)
            {
                totalProbabilty += keyInfo.probabilty;
                if (totalProbabilty >= selectedNum)
                {
                    Debug.Log("Key: " + keyInfo.key + " Prob: " + keyInfo.probabilty*100 + " Dist: " + keyInfo.distance + " ScalDist: " + keyInfo.scaledDistance);
                    return keyInfo.key;
                }
            }
        }

        return null;
    }

    public void PickRandomTarget()
    {
        // get a random point with range to head towards
        float targetX = Random.Range(-5.5f, 4f);
        float targetY = Random.Range(-0.5f, 1f);
        // get a vector from the current point pointing to the random point and target to that
        targetVector = new Vector2(targetX - pointX, targetY - pointY);
        // NOPE OUTDATED LOL > set target time to a number based on current game length(lower the longer) plus the current time
        //targetTime = 60 / ((Time.time - gameStartTime) / 10 + 10f) + Time.time;
        targetTime = 10f + Time.time;
    }

    public void PointMovement() // move the point that calculates key probabilty
    {
        // move the point (target vector / total time alloted for this movement / number of times FixedUpdate fires in a second)
        pointX += targetVector.x / 10 / 50;
        pointY += targetVector.y / 10 / 50;
        // change direction if it is time to do so
        if (Time.time > targetTime)
        {
            PickRandomTarget();
        }

        // used for calculating probablity
        float totalDistance = 0;
        // for each keyInfo find their distance to the point, then add it to total
        foreach (KeyObjectData keyInfo in keyObjectDatas)
        {
            //Debug.Log("Key at " + keyInfo.keyX + ", " + keyInfo.keyY);

            // get the distance to the point
            Vector2 differenceVector = new Vector2 (pointX - keyInfo.keyX, pointY - keyInfo.keyY);

            // set distance to the found distance
            keyInfo.distance = differenceVector.magnitude;
            // invert it because otherwise the further the key is the more likely, and we want the other way around
            // additionally, raise it an exponent to make the closer keys even more likely.
            keyInfo.scaledDistance = 1 / Mathf.Pow(keyInfo.distance, distanceScaleExponent);
            
            // is the found scaled distance large enough that it actually matters
            if (keyInfo.scaledDistance > distanceCutoff)
            {
                // add distance to total
                totalDistance += keyInfo.scaledDistance;
                // include
                keyInfo.isIncluded = true;
            }
            else
            {
                // exclude
                // loser
                keyInfo.isIncluded = false;
            }
        }
        // once again iterate through layout, this finding probabilty of each key
        foreach (KeyObjectData keyInfo in keyObjectDatas)
        {
            // do we actually care about the key this frame?
            if (keyInfo.isIncluded)
            {
                keyInfo.probabilty = keyInfo.scaledDistance / totalDistance;
            }
        }
    }

    public void AlterPlayerValue(PlayerValue valueId, float alterAmount)
    {
        // I know I *could* just do something like "value+=1"
        // but if I want certain particles to always play whenever the value is altered,
        // then a centralized function where all of that is controlled is ideal

        if (valueId == PlayerValue.None)
        {
            // you moron Sam, how could you have forgot the id?
        }
        else if (valueId == PlayerValue.Score)
        {
            Debug.Log("Score Added.");
            // alter the score
            playerScore += (int)alterAmount;
            // then find the desired effect and play it
            if (alterAmount > 0)
            {
                // yay! yippee! hooray!
            }
            else
            {
                // :( life is awful and everthing hurts. without my score, its just not worth it anymore
            }
        }
        else if (valueId == PlayerValue.Lives)
        {
            // alter the lives
            playerLives += (int)alterAmount;
            // then find the desired effect and play it
            if (alterAmount > 0)
            {
                // unlikely we'll add a life gain mechanic, but here is it's spot if we do
            }
            else
            {
                // ouch

                // die
                if (playerLives <= 0)
                {
                    EndGame();
                }
            }
        }
        else if (valueId == PlayerValue.Shields)
        {
            // alter the current Shield count
            playerShields += (int)alterAmount;

            // then find the desired effect and play it
            if (alterAmount > 0)
            {
                // you're on fire dude! keep that streak up!
            }
            else
            {
                // ouch, but less becuase it was blocked
            }
        }
    }

    public void CreateParticleEffect(ParticleEffect particleId, Transform locationInfo)
    {
        // instatiate a particle at the specified transform's position
        // this function asks for a transform and not a Vector2, becuase I forsee some partice effect requiring rotation
    }

    public void SetupLayout(string layout)
    {
        char[] layoutArray = null;
        string layoutText = "";
        if (layout == "QWERTY")
        {
            layoutText = "1234567890QWERTYUIOPASDFGHJKLZXCVBNM";
            layoutArray = layoutText.ToCharArray();
        }

        // make sure that the keyLayoutObject is setup
        keyLayoutObject.GetComponent<KeyLayoutData>().Setup();
        // get all key objects in scene as an array
        List<GameObject> keyObjects = keyLayoutObject.GetComponent<KeyLayoutData>().children;
        int index = 0;
        // iterate through that array, adding their KeyObjectData to the layout and setting it's key
        foreach (GameObject keyObject in keyObjects)
        {
            KeyObjectData keyObjectData = keyObject.GetComponent<KeyObjectData>();
            // add the key object to layout
            // (I know a list would be easier, but I want to use an array becuase the length won't change after this function finishes)
            keyObjectDatas = keyObjectDatas.Append(keyObjectData).ToArray();
            // set the object's key
            keyObjectData.key = layoutArray[index].ToString();
            // send the all clear to the key object
            keyObjectData.Setup();
            index++;
        }
    }

    public void EndGame()
    {
        isGameActive = false;

        // send required data
        dataManager.lastScore = playerScore;
        dataManager.lastAccuracy = playerAccuracy;
        
        // delete all input objects
        inputObjectManager.Purge();

        // delete all life and shield objects
        FindAnyObjectByType<LivesDisplayer>().Purge();

        // go back to main menu
        stateManager.ActivateState(StateManager.State.MainMenu);
    }

    public void StartGame()
    {
        // set max lives, lives, max shields, etc, according to difficulty
        playerLives = startingLives;
        playerMaxShields = startingMaxShields;
        
        // reset all run-dependent values
        playerMisses = 0;
        playerHits = 0;
        playerScore = 0;
        playerStreak = 0;

        // start up other managers
        FindAnyObjectByType<LivesDisplayer>().StartUp();
        

        isGameActive = true;
    }
}
