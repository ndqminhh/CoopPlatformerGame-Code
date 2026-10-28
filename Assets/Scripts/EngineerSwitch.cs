
using UnityEngine;

public class EngineerSwitch : MonoBehaviour
{
    [Header("Door Connection")]
    public CoopDoor linkedDoor;

    [Header("Interaction")]
    public KeyCode activationKey = KeyCode.E;

    [Header("Appearance")]
    public Color activatedColor = Color.green;

    private bool engineerNearby = false;
    private bool isActivated = false;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!engineerNearby || isActivated)
        {
            return;
        }

        if (Input.GetKeyDown(activationKey))
        {
            ActivateSwitch();
        }
    }

    private void ActivateSwitch()
    {
        if (linkedDoor == null)
        {
            Debug.LogWarning(
                "No door assigned to " + gameObject.name
            );
            return;
        }

        isActivated = true;

        linkedDoor.OpenDoor();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = activatedColor;
        }

        Debug.Log("Engineer activated the switch!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player2"))
        {
            engineerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player2"))
        {
            engineerNearby = false;
        }
    }
}