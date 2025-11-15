using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    public string playerName = "Player";
    public Color playerColor = Color.white;
    public int playerId = 0;
    
    [Header("Player Tokens")]
    public tokenMovement[] playerTokens;  // Array of tokens belonging to this player
    
    [Header("References")]
    public DiceMovement diceController;   // Reference to the dice controller
    public GameController gameController; // Reference to game controller
    
    private bool isMyTurn = false;

    void Start()
    {
        InitializePlayer();
    }
    
    void InitializePlayer()
    {
        // Set up all tokens belonging to this player
        for (int i = 0; i < playerTokens.Length; i++)
        {
            if (playerTokens[i] != null)
            {
                playerTokens[i].playerName = playerName + " Token " + (i + 1);
                playerTokens[i].SetTokenColor(playerColor);
            }
        }
        
        Debug.Log($"{playerName} initialized with {playerTokens.Length} tokens");
    }

    // Check if this player can move any token with the given dice value
    public bool CanMoveAnyToken(int diceValue)
    {
        foreach (tokenMovement token in playerTokens)
        {
            if (token != null && token.CanMove(diceValue))
            {
                return true;
            }
        }
        return false;
    }

    // Move the first available token (for automatic play)
    public bool MoveFirstAvailableToken(int diceValue)
    {
        foreach (tokenMovement token in playerTokens)
        {
            if (token != null && token.CanMove(diceValue))
            {
                token.MoveToken(diceValue);
                Debug.Log($"{playerName} moved {token.playerName} with dice value {diceValue}");
                return true;
            }
        }
        
        Debug.Log($"{playerName} has no tokens that can move with dice value {diceValue}");
        return false;
    }

    // Move a specific token by index
    public bool MoveTokenByIndex(int tokenIndex, int diceValue)
    {
        if (tokenIndex >= 0 && tokenIndex < playerTokens.Length && playerTokens[tokenIndex] != null)
        {
            if (playerTokens[tokenIndex].CanMove(diceValue))
            {
                playerTokens[tokenIndex].MoveToken(diceValue);
                Debug.Log($"{playerName} moved token {tokenIndex} with dice value {diceValue}");
                return true;
            }
            else
            {
                Debug.Log($"{playerName}'s token {tokenIndex} cannot move with dice value {diceValue}");
                return false;
            }
        }
        
        Debug.Log($"Invalid token index {tokenIndex} for {playerName}");
        return false;
    }

    // Get count of tokens at home (needing 6 to start)
    public int GetTokensAtHomeCount()
    {
        int count = 0;
        foreach (tokenMovement token in playerTokens)
        {
            if (token != null && token.IsAtHome())
            {
                count++;
            }
        }
        return count;
    }

    // Get count of tokens in play
    public int GetTokensInPlayCount()
    {
        int count = 0;
        foreach (tokenMovement token in playerTokens)
        {
            if (token != null && token.IsInPlay())
            {
                count++;
            }
        }
        return count;
    }

    // Reset all player tokens to home
    public void ResetAllTokens()
    {
        foreach (tokenMovement token in playerTokens)
        {
            if (token != null)
            {
                token.ResetToStart();
            }
        }
        Debug.Log($"{playerName} - All tokens reset to home");
    }

    // Get player status for UI display
    public string GetPlayerStatus()
    {
        int tokensAtHome = GetTokensAtHomeCount();
        int tokensInPlay = GetTokensInPlayCount();
        
        return $"{playerName}: {tokensAtHome} at home, {tokensInPlay} in play";
    }

    // Set player turn state
    public void SetMyTurn(bool isMyTurn)
    {
        this.isMyTurn = isMyTurn;
        Debug.Log($"{playerName} turn: {(isMyTurn ? "Started" : "Ended")}");
    }

    // Check if it's this player's turn
    public bool IsMyTurn()
    {
        return isMyTurn;
    }
}