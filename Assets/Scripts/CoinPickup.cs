using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinPickup : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {

        // Check if the object that touched the coin is the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();
            if (scoreManager != null)
            {
                scoreManager.AddCoin();
            }
            Destroy(gameObject);
        }
    }
}