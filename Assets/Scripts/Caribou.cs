using UnityEngine;

public class Caribou : Entity
{
    // References set by Init
    private WolfManager wolfManager;

    [Header("Energy")]
    [SerializeField] private float threatRadius = 8f;
    [SerializeField] private float energyLossPerWolfPerSecond = 0.02f; 

    private float energy = 1f;
    public float Energy => energy;

    public private void Init(WolfManager wolfManager)
    {
        this.wolfManager = wolfManager;
    }

    private void Update()
    {
        DrainEnergy(); // Drains energy when wolves are nearby
    }

    private void DrainEnergy()
    {   
        // Count the # of wolves within threatRadius
        int nearbyWolves = 0;
        foreach (Wolf wolf in wolfManager.Wolves)
        {
            float distance = Vector3.Distance(transform.position, wolf.transform.position);
            if (distance < threatRadius)
            {
                nearbyWolves++;
            }
        }

        // Reduce energy based on # of wolves
        energy -= nearbyWolves * energyLossPerWolfPerSecond * Time.deltaTime;
        energy = Mathf.Clamp01(energy); // Keep energy between 0 and 1
    }

    public void RestoreEnergy(float amount)
    {   
        // Add amount and keep energy between 0 and 1
        energy = Mathf.Clamp01(energy + amount); 
    }
}