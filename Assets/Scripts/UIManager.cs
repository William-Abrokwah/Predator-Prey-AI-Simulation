using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private TMP_Text pointsText;
    
    // Starts at -1 so the 1st update always writes the text
    private int lastShownPoints = -1; 

    private void Update()
    {
        // Only rewrite the text when the number has changed.
        if (resourceManager.Points != lastShownPoints)
        {
            lastShownPoints = resourceManager.Points;
            pointsText.text = "Points: " + lastShownPoints;
        }
    }
}
