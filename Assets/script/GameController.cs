using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [Header("UI References")]
    public Text currentModeText;
    public Text currentPlayerText;
    public Button simultaneousModeButton;
    public Button turnBasedModeButton;
    public Button resetAllTokensButton;
    
    [Header("Game References")]
    public DiceMovement diceMovement;
    public tokenMovement[] allTokens;
    public Player[] players; // Optional: Array of Player objects for advanced management
    
    private bool isSimultaneousMode = true;
    private int currentPlayerIndex = 0;
    private string[] playerNames = {"Red Player", "Blue Player", "Green Player", "Yellow Player"};
    private Color[] playerColors = {Color.red, Color.blue, Color.green, Color.yellow};

    void Start()
    {
        SetupUI();
        SetupTokens();
        UpdateUI();
    }
    
    void SetupUI()
    {
        // Setup button listeners
        if (simultaneousModeButton != null)
        {
            simultaneousModeButton.onClick.AddListener(() => {
                SetSimultaneousMode();
            });
        }
        
        if (turnBasedModeButton != null)
        {
            turnBasedModeButton.onClick.AddListener(() => {
                SetTurnBasedMode();
            });
        }
        
        if (resetAllTokensButton != null)
        {
            resetAllTokensButton.onClick.AddListener(() => {
                ResetAllTokens();
            });
        }
    }
    
    void SetupTokens()
    {
        // Assign names and colors to tokens
        for (int i = 0; i < allTokens.Length && i < playerNames.Length; i++)
        {
            if (allTokens[i] != null)
            {
                allTokens[i].playerName = playerNames[i];
                allTokens[i].SetTokenColor(playerColors[i]);
            }
        }
        
        // Setup Player objects if they exist
        SetupPlayers();
    }
    
    void SetupPlayers()
    {
        if (players != null && players.Length > 0)
        {
            for (int i = 0; i < players.Length && i < playerNames.Length; i++)
            {
                if (players[i] != null)
                {
                    players[i].playerName = playerNames[i];
                    players[i].playerColor = playerColors[i];
                    players[i].playerId = i;
                    players[i].diceController = diceMovement;
                    players[i].gameController = this;
                }
            }
            Debug.Log($"Initialized {players.Length} Player objects");
        }
    }
    
    public void SetSimultaneousMode()
    {
        isSimultaneousMode = true;
        if (diceMovement != null)
        {
            diceMovement.SetSimultaneousMode();
        }
        UpdateUI();
        Debug.Log("Switched to Simultaneous Mode - All tokens move together!");
    }
    
    public void SetTurnBasedMode()
    {
        isSimultaneousMode = false;
        if (diceMovement != null)
        {
            diceMovement.SetTurnBasedMode();
        }
        UpdateUI();
        Debug.Log("Switched to Turn-Based Mode - Tokens move one at a time!");
    }
    
    public void ResetAllTokens()
    {
        foreach (tokenMovement token in allTokens)
        {
            if (token != null)
            {
                token.ResetToStart();
            }
        }
        currentPlayerIndex = 0;
        UpdateUI();
        Debug.Log("All tokens reset to starting positions!");
    }
    
    void UpdateUI()
    {
        if (currentModeText != null)
        {
            currentModeText.text = isSimultaneousMode ? 
                "Mode: All Tokens Move Together" : 
                "Mode: Turn-Based Movement";
        }
        
        if (currentPlayerText != null && !isSimultaneousMode)
        {
            if (currentPlayerIndex < playerNames.Length)
            {
                currentPlayerText.text = $"Current Turn: {playerNames[currentPlayerIndex]}";
                currentPlayerText.color = playerColors[currentPlayerIndex];
            }
        }
        else if (currentPlayerText != null)
        {
            currentPlayerText.text = "All Players Move Together";
            currentPlayerText.color = Color.white;
        }
    }
    
    // Call this when a turn is completed in turn-based mode
    public void NextPlayer()
    {
        if (!isSimultaneousMode)
        {
            // Set current player turn to false
            if (players != null && currentPlayerIndex < players.Length && players[currentPlayerIndex] != null)
            {
                players[currentPlayerIndex].SetMyTurn(false);
            }
            
            currentPlayerIndex = (currentPlayerIndex + 1) % playerNames.Length;
            
            // Set new current player turn to true
            if (players != null && currentPlayerIndex < players.Length && players[currentPlayerIndex] != null)
            {
                players[currentPlayerIndex].SetMyTurn(true);
            }
            
            UpdateUI();
        }
    }
    
    // Get detailed game status including player information
    public string GetDetailedGameStatus()
    {
        string status = $"Game Mode: {(isSimultaneousMode ? "Simultaneous" : "Turn-Based")}\n";
        
        if (players != null && players.Length > 0)
        {
            status += "Player Status:\n";
            foreach (Player player in players)
            {
                if (player != null)
                {
                    status += $"- {player.GetPlayerStatus()}\n";
                }
            }
        }
        
        return status;
    }
}