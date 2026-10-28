
using UnityEngine;

public class ExitZone : MonoBehaviour
{
    private bool player1Inside = false;
    private bool player2Inside = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player1"))
        {
            player1Inside = true;
        }

        if (other.CompareTag("Player2"))
        {
            player2Inside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player1"))
        {
            player1Inside = false;
        }

        if (other.CompareTag("Player2"))
        {
            player2Inside = false;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (!player1Inside || !player2Inside)
        {
            return;
        }

        if (!GameManager.Instance.AllCrystalsCollected)
        {
            return;
        }

        GameManager.Instance.WinLevel();
    }
}
