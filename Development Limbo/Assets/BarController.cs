using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    [Header("Bar Values")]
    public float maxValue;
    public float minValue;
    public float startingValue;
    public float value;

    [Header("Bar Config")]
    public bool doGreenToRedTransition;
    public enum ScaleLoc
    {
        UpDownMid,
        LeftRight,
        LeftRightMid
    }
    public ScaleLoc barScaleLocation;
    public float barSizeX;
    public float barSizeY;
    private RectTransform barTransform;
    public Vector2 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barTransform = gameObject.GetComponent<RectTransform>();
        startPos = barTransform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        // scale the bar as directed
        if (barScaleLocation == ScaleLoc.UpDownMid)
        {
            // scale from middle on the y axis
            barTransform.sizeDelta = new Vector2(barSizeX, (value / maxValue) * barSizeY);
        }
        else if (barScaleLocation == ScaleLoc.LeftRightMid)
        {
            // scale from middle on the x axis
            barTransform.sizeDelta = new Vector2((value / maxValue) * barSizeX, barSizeY);
        }
        else if (barScaleLocation == ScaleLoc.LeftRight)
        {
            // scale from side on the x axis
            barTransform.sizeDelta = new Vector2((value / maxValue) * barSizeX, barSizeY);
            // position the bar correctly pls
            barTransform.localPosition = new Vector2(startPos.x - barSizeX / 2 + (value / maxValue) * barSizeX / 2, startPos.y);
        }

        if (doGreenToRedTransition)
        {
            gameObject.GetComponent<Image>().color = Color.HSVToRGB(((value / maxValue) * 130f) / 360f, 1f, 1f);
        }

    }
}
