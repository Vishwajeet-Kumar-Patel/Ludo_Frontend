using UnityEngine;
using UnityEngine.UI;

public class GameStatusDisplay : MonoBehaviour
{
    [Header("UI References")]
    public Text statusText;
    public Text instructionsText;
    public Button resetButton;
    
    [Header("Game References")]
    public DiceMovement diceMovement;
    
    void Start()
    {
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(() => {
                if (diceMovement != null)
                {
                    diceMovement.ResetAllTokensToHome();
                    UpdateDisplay();
                }
            });
        }
        
        UpdateDisplay();
        UpdateInstructions();
    }
    
    void Update()
    {
        // Update display every frame to show current status
        UpdateDisplay();
    }
    
    void UpdateDisplay()
    {
        if (statusText != null && diceMovement != null)
        {
            statusText.text = diceMovement.GetGameStatus();
        }
    }
    
    void UpdateInstructions()
    {
        if (instructionsText != null)
        {
            instructionsText.text = "GAME RULES:\n" +
                                  "• Roll 6 to start your token\n" +
                                  "• Land on opponent to send them home\n" +
                                  "• Rolling 6 gives you another turn\n" +
                                  "• First to finish wins!";
        }
    }
}