using UnityEngine;

public class tokenMovement : MonoBehaviour
{
    [Header("Token Settings")]
    public Transform[] pathPoints; // Assign the board path points in order in the Inspector
    public string playerName = "Player"; // Name of the player (Red, Blue, etc.)
    public Color tokenColor = Color.white; // Color of this token
    public Transform homePosition; // Starting home position (where token waits for 6)
    
    [Header("Movement Settings")]
    public float moveSpeed = 3f; // Speed of movement animation
    
    [Header("Game State")]
    public bool hasStarted = false; // Has the token left home yet?
    public bool isInPlay = false; // Is the token currently on the board?
    
    private int currentPointIndex = -1; // -1 means at home, 0+ means on path
    private SpriteRenderer spriteRenderer;
    private Vector3 originalHomePosition;

    void Start()
    {
        // Set token color if SpriteRenderer exists
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = tokenColor;
        }
        
        // Store original home position
        if (homePosition != null)
        {
            originalHomePosition = homePosition.position;
            transform.position = originalHomePosition;
        }
        else
        {
            originalHomePosition = transform.position;
        }
        
        Debug.Log($"{playerName} token initialized at home position");
    }

    public bool CanMove(int diceValue)
    {
        // Token can move if:
        // 1. It hasn't started yet and dice is 6 (to leave home)
        // 2. It has started and is in play (can move with any dice value)
        
        if (!hasStarted && diceValue == 6)
        {
            Debug.Log($"{playerName} can start with a 6!");
            return true; // Can start with a 6
        }
        else if (hasStarted && isInPlay)
        {
            Debug.Log($"{playerName} can move {diceValue} steps (already in play)");
            return true; // Can continue moving with any dice value
        }
        else if (!hasStarted && diceValue != 6)
        {
            Debug.Log($"{playerName} needs to roll a 6 to start (rolled {diceValue})");
            return false;
        }
        
        return false; // Cannot move
    }

    public void MoveToken(int steps)
    {
        if (!CanMove(steps))
        {
            if (!hasStarted)
            {
                Debug.Log($"{playerName} needs to roll a 6 to start!");
            }
            return;
        }
        
        Debug.Log($"{playerName} token moving {steps} steps from position {currentPointIndex}");
        StartCoroutine(MoveAlongPath(steps));
    }

    private System.Collections.IEnumerator MoveAlongPath(int steps)
    {
        // If token hasn't started yet and rolled 6, move to first position
        if (!hasStarted && steps == 6)
        {
            Debug.Log($"{playerName} starting from home with a 6!");
            hasStarted = true;
            isInPlay = true;
            currentPointIndex = 0; // Move to first position on the board
            
            Vector3 startPos = transform.position;
            Vector3 firstPos = pathPoints[0].position;

            // Smooth movement to first position
            float elapsed = 0f;
            float moveDuration = 1f / moveSpeed;

            while (elapsed < moveDuration)
            {
                transform.position = Vector3.Lerp(startPos, firstPos, elapsed / moveDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.position = firstPos;
            transform.SetParent(pathPoints[0]);
            
            Debug.Log($"{playerName} is now on the board at position 0!");
            CheckForTokenCollision(pathPoints[0]);
        }
        else if (hasStarted && isInPlay)
        {
            // Normal movement for tokens already in play
            for (int i = 0; i < steps; i++)
            {
                if (currentPointIndex + 1 < pathPoints.Length)
                {
                    currentPointIndex++;
                    Vector3 nextPos = pathPoints[currentPointIndex].position;

                    // Smooth movement with adjustable speed
                    float elapsed = 0f;
                    float moveDuration = 1f / moveSpeed;
                    Vector3 startPos = transform.position;

                    while (elapsed < moveDuration)
                    {
                        transform.position = Vector3.Lerp(startPos, nextPos, elapsed / moveDuration);
                        elapsed += Time.deltaTime;
                        yield return null;
                    }

                    transform.position = nextPos;

                    yield return new WaitForSeconds(0.1f);
                    
                    // Check for collision only on the final landing position
                    if (i == steps - 1)
                    {
                        transform.SetParent(pathPoints[currentPointIndex]);
                        CheckForTokenCollision(pathPoints[currentPointIndex]);
                    }
                }
                else
                {
                    Debug.Log($"{playerName} has reached the end of the path!");
                    break;
                }
            }
        }
    }

    void CheckForTokenCollision(Transform tokenTransform)
    {
        //SendBackHome();
        //CheckForTokenCollision(tokenTransform);

        int childCount = tokenTransform.childCount;
        Debug.Log($"Token at position {currentPointIndex} has {childCount} tokens.");

        if (childCount > 1) // More than one token at this position
        {
            for (int i = 0; i < childCount; i++)
            {
                Transform otherToken = tokenTransform.GetChild(i);
                if (otherToken != this.transform)
                {
                    Debug.Log($"{playerName} captured {otherToken.GetComponent<tokenMovement>().playerName}'s token!");
                    otherToken.GetComponent<tokenMovement>().SendBackHome();
                    StartCoroutine(CaptureEffect());
                    break; // Only capture one token per move
                }
            }
        }


        /* Find all other tokens in the scene
        tokenMovement[] allTokens = FindObjectsByType<tokenMovement>(FindObjectsSortMode.None);
        
        foreach (tokenMovement otherToken in allTokens)
        {
            // Skip self and tokens not in play
            if (otherToken == this || !otherToken.isInPlay) continue;
            
            // Check if tokens are at the same position (within small distance)
            float distance = Vector3.Distance(transform.position, otherToken.transform.position);
            
            if (distance < 0.5f) // Adjust this threshold as needed
            {
                Debug.Log($"{playerName} captured {otherToken.playerName}'s token!");
                
                // Send the other token back home
                SendBackHome();
                
                // Visual feedback for capture
                StartCoroutine(CaptureEffect());
                
                break; // Only capture one token per move
            }
        }*/
    }
    
    System.Collections.IEnumerator CaptureEffect()
    {
        // Simple visual effect for capturing
        Vector3 originalScale = transform.localScale;
        
        // Scale up briefly
        for (float t = 0; t < 0.2f; t += Time.deltaTime)
        {
            float scale = Mathf.Lerp(1f, 1.3f, t / 0.2f);
            transform.localScale = originalScale * scale;
            yield return null;
        }
        
        // Scale back down
        for (float t = 0; t < 0.2f; t += Time.deltaTime)
        {
            float scale = Mathf.Lerp(1.3f, 1f, t / 0.2f);
            transform.localScale = originalScale * scale;
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
    
    public void SendBackHome()
    {
        Debug.Log($"{playerName} token sent back home!");
        
        hasStarted = false;
        isInPlay = false;
        currentPointIndex = -1;
        
        // Move back to home position
        StartCoroutine(ReturnHomeAnimation());
    }

    System.Collections.IEnumerator ReturnHomeAnimation()
    {
        Vector3 startPos = transform.position;
        Vector3 homePos = originalHomePosition;

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(startPos, homePos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = homePos;
        transform.SetParent(null); // Detach from any path point
        Debug.Log($"{playerName} is back at home position");
    }
    
    // Method to reset token to starting position
    public void ResetToStart()
    {
        hasStarted = false;
        isInPlay = false;
        currentPointIndex = -1;
        transform.position = originalHomePosition;
        transform.SetParent(null); // Detach from any path point
        Debug.Log($"{playerName} token reset to home");
    }
    
    // Method to get current position
    public int GetCurrentPosition()
    {
        return currentPointIndex;
    }
    
    // Method to set token color
    public void SetTokenColor(Color color)
    {
        tokenColor = color;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
        }
    }
    
    // Check if token is at home
    public bool IsAtHome()
    {
        return !hasStarted;
    }
    
    // Check if token is in play
    public bool IsInPlay()
    {
        return isInPlay;
    }
}
