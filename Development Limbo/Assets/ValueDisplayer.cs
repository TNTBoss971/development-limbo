using System.Linq;
using TMPro;
using UnityEngine;

public class ValueDisplayer : MonoBehaviour
{
    private GameManager gameManager;
    private DataManager dataManager;
    private TextMeshProUGUI textMeshPro; // the display text

    public string valueString;
    public string templateString;
    public enum DisplayValue { Score,Accuracy,Lives }
    public DisplayValue value;
    public enum ValueLocation { GameManager, DataManager }
    public ValueLocation location;

    public bool addZerosAtEnd;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        dataManager = FindAnyObjectByType<DataManager>();
        textMeshPro = GetComponent<TextMeshProUGUI>(); // gets the text mesh
    }

    // Update is called once per frame
    void Update()
    {
        // count the number of placeholder characters there are
        // this is not only determines how many 0s we need, but also the max length of the value string
        int valueCharacterCount = templateString.Split('#').Length - 1;

        // constantly find and set the stored value
        // score
        if (value == DisplayValue.Score)
        {
            if (location == ValueLocation.GameManager)
            {
                valueString = gameManager.playerScore.ToString();
            }
            if (location == ValueLocation.DataManager)
            {
                valueString = dataManager.lastScore.ToString();
            }
        }
        // accuracy
        if (value == DisplayValue.Accuracy)
        {
            if (location == ValueLocation.GameManager)
            {
                valueString = (gameManager.playerAccuracy * 100).ToString();
            }
            if (location == ValueLocation.DataManager)
            {
                valueString = (dataManager.lastAccuracy * 100).ToString();
            }
        }
        // lives
        if (value == DisplayValue.Lives)
        {
            if (location == ValueLocation.GameManager)
            {
                valueString = gameManager.playerLives.ToString();
            }
            if (location == ValueLocation.DataManager)
            {
                valueString = "0";
            }
        }
        // if valueString is too long (should really only happen with long floats like Accuracy) then trim it
        if (valueString.Count() > valueCharacterCount)
        {
            valueString = valueString.Substring(0, valueCharacterCount - 1);
        }

        // find first portion
        string displayText = templateString.Split('#')[0];

        if (addZerosAtEnd)
        {
            displayText += valueString;
        }

        for (int i = 0; i < valueCharacterCount - valueString.Length; i++)
        {
            displayText += "0";
        }

        if (!addZerosAtEnd)
        {
            displayText += valueString;
        }
        textMeshPro.text = displayText;
    }
}
