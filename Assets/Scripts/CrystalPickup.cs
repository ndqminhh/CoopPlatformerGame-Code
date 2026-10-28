
using UnityEngine;

public class CrystalPickup : MonoBehaviour
{
    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player1"))
        {
            return;
        }

        if (isCollected)
        {
            return;
        }

        isCollected = true;

        GameManager.Instance.CollectCrystal();

        Destroy(gameObject);
    }
}
