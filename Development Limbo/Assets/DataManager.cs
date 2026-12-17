using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Rendering;

public class DataManager : MonoBehaviour
{
    [Header("Required Runtime Values")]
    public int lastScore; // required by Results to calculate lore
    public float lastAccuracy; // required by Results to calculate lore
    public int difficulty; // required by Gameplay, evunatlly
    public int loreLevel; // required by MainMenu to find which lore entries to display

    public float loreProgress;
    public float loreThreshold;

    public float existingPrecentage;
    public float newPrecentage;

    public int netLoreLevel; // required for displaying how much lore the player got last run
    public float netLoreProgress;
    

    public enum CallableCalculations { LoreLevel };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void Calculate(CallableCalculations calledCalculation)
    {
        if (calledCalculation == CallableCalculations.LoreLevel)
        {
            existingPrecentage = newPrecentage;

            netLoreProgress = lastScore * lastAccuracy;
            float totalProgress = loreProgress + netLoreProgress;
            loreThreshold = Mathf.Pow(2, loreLevel) * 10;


            // figure out how many loreLevels the player gained.
            netLoreLevel = 0;
            while (loreThreshold < totalProgress)
            {
                // subtract from progress
                totalProgress -= loreThreshold;
                // add to net
                netLoreLevel++;
                // find next threshold
                loreThreshold = Mathf.Pow(2, loreLevel+netLoreLevel) * 10;
            }
            loreLevel += netLoreLevel;
            loreProgress = totalProgress;

            newPrecentage = loreProgress / loreThreshold;
        }
        
        

        //return true; // if needed, indicates when done
    }
}
