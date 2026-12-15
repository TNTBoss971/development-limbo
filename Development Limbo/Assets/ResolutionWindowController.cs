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

    public float[] fillSplitTimes;
    public int currentSplit;

    public int previousLoreLevel;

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
            previousLoreLevel = dataManager.loreLevel - dataManager.netLoreLevel + currentSplit;
            progressBar.maxValue = Mathf.Pow(2, previousLoreLevel) * 10;
            progressBar.value = dataManager.loreProgress - dataManager.netLoreProgress + dataManager.netLoreProgress * ((Time.time - fillStartTime) / fillTime);

            if (Time.time > fillEndTime)
            {
                isFilling = false;
            }
        }
    }

    private void Awake()
    {
        isFilling = true;
        fillStartTime = Time.time;
        fillEndTime = Time.time + fillTime;

        fillSplitTimes = new float[dataManager.netLoreLevel+1];
        for (int i = 0; i < dataManager.netLoreLevel+1; i++)
        {
            fillSplitTimes[i] = fillStartTime / (dataManager.netLoreLevel + 1) * i;
        }
        currentSplit = 0;
    }
}
