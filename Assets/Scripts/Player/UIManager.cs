using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private CaribouManager caribouManager;
    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private TMP_Text planText;
    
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

        // Show every living caribou's goal and plan (required: current plan and active action)
        List<string> lines = new List<string>();
        for (int i = 0; i < caribouManager.Caribous.Count; i++)
        {
            Caribou caribou = caribouManager.Caribous[i];
            lines.Add("Caribou " + (i + 1) + " (energy " + caribou.Energy.ToString("0.00") + "): " + caribou.DescribePlan());
        }
        planText.text = string.Join("\n", lines);
    }
}
