using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    [Header("Bar Values")]
    public float maxValue;
    public float minValue;
    public float startingValue;
    public float value;

    public Transform[] children = new Transform[0];
    public Vector2[] childrenStartPosition = new Vector2[0];

    [Header("Bar Config")]
    public bool doGreenToRedTransition;
    public bool repositionChildren;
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
        
        // get all children
        for (int i = 0; i < transform.childCount; i++)
        {
            children.Append(transform.GetChild(i));
            childrenStartPosition.Append(transform.GetChild(i).localPosition);
        }
    }

    // Update is called once per frame
    void Update()
    {
        bool isScalingUpDown = barScaleLocation == ScaleLoc.UpDownMid;
        bool isScalingFromSide = barScaleLocation == ScaleLoc.LeftRight;

        float verticalScaleValue = 1;
        float horizontalScaleValue = 1;

        if (isScalingUpDown)
        {
            verticalScaleValue = (value / maxValue);
        }
        else
        {
            horizontalScaleValue = (value / maxValue);
        }

        // scale the bar as directed
        barTransform.sizeDelta = new Vector2(horizontalScaleValue * barSizeX, verticalScaleValue * barSizeY);
        
        // position the bar correctly pls
        if (isScalingFromSide)
        {
            barTransform.localPosition = new Vector2(startPos.x - barSizeX / 2 + horizontalScaleValue * barSizeX / 2, startPos.y);
        }

        if (repositionChildren)
        {
            for (int i = 0; i < children.Length; i++)
            {
                Transform child = children[i];
                child.localPosition = new Vector2(childrenStartPosition[i].x * horizontalScaleValue, childrenStartPosition[i].y * verticalScaleValue);
            }
        }
        

        if (doGreenToRedTransition)
        {
            gameObject.GetComponent<Image>().color = Color.HSVToRGB(((value / maxValue) * 130f) / 360f, 1f, 1f);
        }

    }
}
