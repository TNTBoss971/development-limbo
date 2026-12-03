using UnityEngine;

public class DataManager : MonoBehaviour
{
    [Header("Required Runtime Values")]
    public int lastScore; // required by Results to calculate lore
    public int lastAccuracy; // required by Results to calculate lore
    public int difficulty; // required by Gameplay, evunatlly
    public int loreLevel; // required by MainMenu to find which lore entries to display/

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
