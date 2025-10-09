using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DiceMovement : MonoBehaviour
{
    [Header("Dice Visual")]
    public Sprite[] diceFaces;         // Assign 6 sprites in inspector
    private int diceValue;

    public GameObject diceAnimator;
    public GameObject diceImage;

    [Header("Token Movement")]
    public tokenMovement[] allTokens;  // Array to hold all tokens (red, blue, etc.)
    
    [Header("Movement Options")]
    public bool moveAllTokensSimultaneously = true;  // Toggle for simultaneous movement
    public bool moveTokensInTurns = false;           // Toggle for turn-based movement
    
    private int currentPlayerIndex = 0;  // For turn-based movement

    public void diceRoll()
    {
        diceAnimator.SetActive(true);
        diceImage.SetActive(false);

        StartCoroutine(rollTheDice());
    }

    public IEnumerator rollTheDice()
    {
        yield return new WaitForSeconds(0.6f);

        diceValue = (6);//Random.Range(1, 7); // 1 to 6 (actual dice values)
        Debug.Log("Dice rolled: " + diceValue);

        diceAnimator.SetActive(false);
        diceImage.SetActive(true);
        diceImage.GetComponent<Image>().sprite = diceFaces[diceValue - 1]; // diceValue is 1-based, array is 0-based
        
        // Move tokens based on selected mode
        if (moveAllTokensSimultaneously)
        {
            MoveAllTokensSimultaneously();
        }
        else if (moveTokensInTurns)
        {
            MoveCurrentPlayerToken();
        }
        else
        {
            // Default: move all tokens
            MoveAllTokensSimultaneously();
        }
    }
    
    void MoveAllTokensSimultaneously()
    {
        Debug.Log("Moving all tokens simultaneously!");
        
        bool anyTokenMoved = false;
        
        // Check each token and move only if it can move
        foreach (tokenMovement token in allTokens)
        {
            if (token != null && token.CanMove(diceValue))
            {
                token.MoveToken(diceValue);
                anyTokenMoved = true;
            }
            else if (token != null && !token.CanMove(diceValue))
            {
                if (!token.IsInPlay() && diceValue != 6)
                {
                    Debug.Log($"{token.playerName} needs to roll a 6 to start!");
                }
            }
        }
        
        if (!anyTokenMoved)
        {
            Debug.Log("No tokens could move this turn!");
        }
    }
    
    void MoveCurrentPlayerToken()
    {
        if (allTokens.Length > 0)
        {
            tokenMovement currentToken = allTokens[currentPlayerIndex];
            
            if (currentToken != null)
            {
                if (currentToken.CanMove(diceValue))
                {
                    Debug.Log($"Moving {currentToken.playerName}'s token");
                    currentToken.MoveToken(diceValue);
                }
                else
                {
                    if (!currentToken.IsInPlay() && diceValue != 6)
                    {
                        Debug.Log($"{currentToken.playerName} needs to roll a 6 to start!");
                    }
                }
            }
            
            // Switch to next player (unless they rolled a 6, then they get another turn)
            if (diceValue != 6)
            {
                currentPlayerIndex = (currentPlayerIndex + 1) % allTokens.Length;
            }
            else
            {
                Debug.Log($"{allTokens[currentPlayerIndex].playerName} rolled a 6! Gets another turn!");
            }
        }
    }
    
    // Public methods to change movement mode during runtime
    public void SetSimultaneousMode()
    {
        moveAllTokensSimultaneously = true;
        moveTokensInTurns = false;
        Debug.Log("Mode: All tokens move simultaneously");
    }
    
    public void SetTurnBasedMode()
    {
        moveAllTokensSimultaneously = false;
        moveTokensInTurns = true;
        Debug.Log("Mode: Tokens move in turns");
    }
    
    public int GetLastDiceValue()
    {
        return diceValue;
    }
    
    // Method to get current game status
    public string GetGameStatus()
    {
        string status = $"Last Roll: {diceValue}\n";
        
        foreach (tokenMovement token in allTokens)
        {
            if (token != null)
            {
                if (token.IsAtHome())
                {
                    status += $"{token.playerName}: At Home (needs 6 to start)\n";
                }
                else if (token.IsInPlay())
                {
                    status += $"{token.playerName}: On board at position {token.GetCurrentPosition()}\n";
                }
            }
        }
        
        return status;
    }
    
    // Method to reset all tokens to home
    public void ResetAllTokensToHome()
    {
        foreach (tokenMovement token in allTokens)
        {
            if (token != null)
            {
                token.ResetToStart();
            }
        }
        Debug.Log("All tokens reset to home positions!");
    }
}
