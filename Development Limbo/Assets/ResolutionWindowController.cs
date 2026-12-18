using UnityEditor.PackageManager;
using UnityEngine;

public class ResolutionWindowController : MonoBehaviour
{
    private StateManager stateManager;
    public DataManager dataManager;

    public BarController progressBar;

    public float fillTime;

    public bool isFilling;
    public float fillStartTime;
    public float fillEndTime;

    [Header("Splits")]
    public float[] fillSplitTimes; // times to tranisition to the next split
    public int currentSplit;

    public int previousLoreLevel;

    public float splitLength; 
    public float existingPercent;
    public float progressValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stateManager = FindAnyObjectByType<StateManager>();
        //dataManager = FindAnyObjectByType<DataManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isFilling)
        {

            // offset time so that it "starts" when the split starts
            float localTime = Time.time - fillStartTime - fillSplitTimes[currentSplit];

            // precentage of how far we are into current split
            float currentSplitPrecentage = localTime / splitLength;

            // assign bar value
            progressBar.value = (progressValue - progressValue * existingPercent) * currentSplitPrecentage + progressValue * existingPercent;
            

            // if at the end of this split
            if (Time.time > fillStartTime + fillSplitTimes[currentSplit+1])
            {
                Debug.Log("Finished Split" + currentSplit);
                // progress to next split
                currentSplit++;
                if (currentSplit > fillSplitTimes.Length-2)
                {
                    isFilling = false;
                }
                else
                {
                    
                    StartSplit();
                }
            }

            // end fill if time is out
            if (Time.time > fillEndTime || currentSplit > fillSplitTimes.Length-1)
            {
                isFilling = false;
            }
        }
    }
    private void StartSplit()
    {
        // define what level to use as basis for current split
        previousLoreLevel = dataManager.loreLevel - dataManager.netLoreLevel + currentSplit;
        // set bar's max value according to current split
        progressBar.maxValue = Mathf.Pow(2, previousLoreLevel) * 10;
        // find starting progress if nessiary
        existingPercent = 0;
        if (currentSplit == 0)
        {
            existingPercent = dataManager.existingPrecentage;
            Debug.Log(existingPercent);
        }

        // find split length
        splitLength = fillSplitTimes[currentSplit + 1] - fillSplitTimes[currentSplit];

        // find how much progress to use as a base value
        progressValue = 0;
        if (currentSplit == dataManager.netLoreLevel) // if it is the last split, 
        {
            progressValue = dataManager.loreProgress; // use current progress in lore level
        }
        else // otherwise, 
        {
            progressValue = progressBar.maxValue; // just use the max of the bar, as we have to fill it all the way up
        }
    }

    private void OnEnable()
    {
        Debug.Log("Resolution Window woke up!");
        // start the fill
        isFilling = true;
        // assign basic times
        fillStartTime = Time.time;
        fillEndTime = Time.time + fillTime;

        // find how many times the bar needs to fill (each fill is a split)
        // there is an extra space for the total time
        fillSplitTimes = new float[dataManager.netLoreLevel+2];
        // divide total time equally amongst all splits
        for (int i = 0; i < dataManager.netLoreLevel+1; i++)
        {
            fillSplitTimes[i] = fillTime / (dataManager.netLoreLevel + 1) * i;
        }
        // set the last value to total time
        fillSplitTimes[fillSplitTimes.Length - 1] = fillTime;
        currentSplit = 0;
        StartSplit();
    }
}
