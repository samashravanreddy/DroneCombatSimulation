using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The Drone to follow
    public Vector3 offset = new Vector3(0, 5, -10); // Camera position relative to drone
    public float smoothSpeed = 5f; // How smooth the camera follows

    void LateUpdate()
    {
        if (target == null) return;

        // Desired position relative to the drone
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);

        // Smoothly move camera
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;

        // Always look at the drone
        transform.LookAt(target);
    }
}
