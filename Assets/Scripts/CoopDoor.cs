
using UnityEngine;

public class CoopDoor : MonoBehaviour
{
    private BoxCollider2D doorCollider;
    private SpriteRenderer doorRenderer;

    private bool isOpen = false;

    private void Awake()
    {
        doorCollider = GetComponent<BoxCollider2D>();
        doorRenderer = GetComponent<SpriteRenderer>();
    }

    public void OpenDoor()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;

        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }

        if (doorRenderer != null)
        {
            doorRenderer.enabled = false;
        }

        Debug.Log("Door opened!");
    }
}
