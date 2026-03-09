using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int playerLives = 3;

    public void TakeDamage()
    {
        playerLives--;
        Debug.Log("Lives remaining: " + playerLives);

        if (playerLives <= 0)
        {
            Debug.Log("GAME OVER!");
            Time.timeScale = 0; 
        }
    }
}