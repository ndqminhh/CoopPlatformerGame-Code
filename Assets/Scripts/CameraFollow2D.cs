
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Player To Follow")]
    public Transform target;

    [Header("Camera Settings")]
    public float smoothTime = 0.2f;

    [Header("Level Boundaries")]
    public bool useBoundaries = true;
    public float minLevelX = -8f;
    public float maxLevelX = 39f;

    private Camera cam;
    private float velocityX;
    private float fixedY;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        fixedY = transform.position.y;
    }

    private void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("Camera target is missing!");
            return;
        }

        float startX = ClampCameraX(target.position.x);

        transform.position = new Vector3(startX, fixedY, transform.position.z);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        float targetX = ClampCameraX(target.position.x);

        float newX = Mathf.SmoothDamp(transform.position.x, targetX, ref velocityX, smoothTime);

        transform.position = new Vector3(newX, fixedY, transform.position.z);
    }

    private float ClampCameraX(float desiredX)
    {
        if (!useBoundaries)
        {
            return desiredX;
        }

        float halfWidth = cam.orthographicSize * cam.aspect;

        float minCameraX = minLevelX + halfWidth;
        float maxCameraX = maxLevelX - halfWidth;

        if (minCameraX > maxCameraX)
        {
            return (minLevelX + maxLevelX) / 2f;
        }

        return Mathf.Clamp(desiredX, minCameraX, maxCameraX);
    }
}
