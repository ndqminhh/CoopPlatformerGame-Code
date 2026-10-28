
using UnityEngine;
using TMPro;

public class PartnerVisibilityUI : MonoBehaviour
{
    [Header("References")]
    public Camera gameCamera;
    public Transform player2;
    public TextMeshProUGUI warningText;

    [Header("Settings")]
    public float edgeMargin = 0.05f;

    private void Start()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        if (gameCamera == null || player2 == null || warningText == null)
        {
            return;
        }

        Vector3 viewPosition = gameCamera.WorldToViewportPoint(player2.position);

        bool offScreen =
            viewPosition.z <= 0 ||
            viewPosition.x < edgeMargin ||
            viewPosition.x > 1f - edgeMargin ||
            viewPosition.y < edgeMargin ||
            viewPosition.y > 1f - edgeMargin;

        if (warningText.gameObject.activeSelf != offScreen)
        {
            warningText.gameObject.SetActive(offScreen);
        }
    }
}
