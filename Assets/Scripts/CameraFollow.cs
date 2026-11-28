
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Camera Settings")]
    public Vector3 offset = new Vector3(0f, 2.6f, -6f);
    public float followSpeed = 10f;
    public float lookHeight = 1.2f;

    [Header("Wall Collision")]
    public float collisionRadius = 0.25f;
    public float wallPadding = 0.3f;
    public float minCameraDistance = 0.5f;

    void LateUpdate()
    {
        if (player == null)
            return;

        // Calculate camera target position
        Vector3 lookPosition =
            player.position + Vector3.up * lookHeight;

        Vector3 desiredPosition =
            player.position + player.rotation * offset;

        Vector3 direction =
            (desiredPosition - lookPosition).normalized;

        float desiredDistance =
            Vector3.Distance(lookPosition, desiredPosition);

        float actualDistance = desiredDistance;

        // Detect walls between player and camera
        RaycastHit[] hits = Physics.SphereCastAll(
            lookPosition,
            collisionRadius,
            direction,
            desiredDistance
        );

        foreach (RaycastHit hit in hits)
        {
            // Ignore player and player children
            if (hit.transform == player ||
                hit.transform.IsChildOf(player))
                continue;

            actualDistance = Mathf.Min(
                actualDistance,
                hit.distance - wallPadding
            );
        }

        actualDistance = Mathf.Max(
            minCameraDistance,
            actualDistance
        );

        // Calculate final camera position
        Vector3 targetPosition =
            lookPosition + direction * actualDistance;

        // Smooth camera movement
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );

        // Always look at player
        transform.LookAt(lookPosition);
    }
}
