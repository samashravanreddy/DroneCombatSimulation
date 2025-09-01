using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;       // Forward/Backward speed
    public float rotationSpeed = 100f; // Rotation speed (degrees per second)
    public float verticalSpeed = 5f;   // Up/Down speed

    [Header("Missile Settings")]
    public GameObject missilePrefab;   // Prefab of missile
    public Transform firePoint;        // Where missile spawns from

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevent physics from messing up rotation
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void Update()
    {
        HandleShooting();
    }

    // ---------------- Movement ----------------
    void HandleMovement()
    {
        // --- Forward / Backward (W, S) ---
        if (Input.GetKey(KeyCode.W))
        {
            rb.MovePosition(rb.position + transform.forward * moveSpeed * Time.fixedDeltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.MovePosition(rb.position - transform.forward * moveSpeed * Time.fixedDeltaTime);
        }

        // --- Rotation Left / Right (A, D) ---
        float rotation = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            rotation = -rotationSpeed * Time.fixedDeltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            rotation = rotationSpeed * Time.fixedDeltaTime;
        }
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, rotation, 0));

        // --- Up / Down (Q, E) ---
        if (Input.GetKey(KeyCode.Q))
        {
            rb.MovePosition(rb.position + Vector3.up * verticalSpeed * Time.fixedDeltaTime);
        }
        if (Input.GetKey(KeyCode.E))
        {
            rb.MovePosition(rb.position - Vector3.up * verticalSpeed * Time.fixedDeltaTime);
        }
    }

    // ---------------- Shooting ----------------
    void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            FireMissile();
        }
    }

    void FireMissile()
{
    if (missilePrefab != null && firePoint != null)
    {
        GameObject missile = Instantiate(missilePrefab, firePoint.position, firePoint.rotation);

        // Ignore collision between drone and missile
        Physics.IgnoreCollision(missile.GetComponent<Collider>(), GetComponent<Collider>());
    }
}
    }

