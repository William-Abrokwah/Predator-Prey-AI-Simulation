using TMPro;
using UnityEngine;

// Stops the simulation once only wolves or only caribou remain, and shows who won
public class GameManager : MonoBehaviour
{
    [SerializeField] private WolfManager wolfManager;
    [SerializeField] private CaribouManager caribouManager;
    [SerializeField] private TMP_Text gameOverText;

    private void Update()
    {
        if (wolfManager.Wolves.Count == 0)
        {
            EndSimulation("The caribou outlived the wolves!");
        }
        else if (caribouManager.Caribous.Count == 0)
        {
            EndSimulation("The wolves ate all the caribou!");
        }
    }

    // Pauses everything and shows the result
    private void EndSimulation(string message)
    {
        gameOverText.text = message;
        Time.timeScale = 0f;   // freezes movement, timers and resource gain
        enabled = false;       // stop checking
    }
}
