using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform[] waypoints;
    private int currentWaypoint = 0;

    [Header("Detection Settings")]
    public float detectionRange = 10f;
    public Transform drone;

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1f;
    public float bulletSpeed = 20f;

    private float nextFireTime = 0f;
    private NavMeshAgent agent;
    private bool chasingDrone = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (waypoints.Length > 0)
            agent.SetDestination(waypoints[currentWaypoint].position);
    }

    void Update()
    {
        if (drone == null) return;

        float distanceToDrone = Vector3.Distance(transform.position, drone.position);

        if (distanceToDrone <= detectionRange)
        {
            // Stop patrol and face the drone
            chasingDrone = true;
            agent.isStopped = true;
            transform.LookAt(drone);

            ShootAtDrone();
        }
        else
        {
            // Resume patrol
            if (chasingDrone)
            {
                agent.isStopped = false;
                chasingDrone = false;
                GoToNextWaypoint();
            }

            if (!agent.pathPending && agent.remainingDistance < 0.5f)
                GoToNextWaypoint();
        }
    }

    void GoToNextWaypoint()
    {
        if (waypoints.Length == 0) return;

        currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        agent.SetDestination(waypoints[currentWaypoint].position);
    }

  void ShootAtDrone()
{
    if (Time.time > nextFireTime)
    {
        nextFireTime = Time.time + 1f / fireRate;

        // Direction from firePoint to Drone
        Vector3 direction = (drone.position - firePoint.position).normalized;

        // Rotate ONLY the firePoint
        firePoint.rotation = Quaternion.LookRotation(direction);

        // Spawn bullet
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Check Rigidbody
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.velocity = direction * bulletSpeed;
        }
        else
        {
            Debug.LogError("Bullet prefab missing Rigidbody!");
        }

        // Prevent self-collision
        Collider enemyCollider = GetComponent<Collider>();
        Collider bulletCollider = bullet.GetComponent<Collider>();
        if (enemyCollider != null && bulletCollider != null)
        {
            Physics.IgnoreCollision(bulletCollider, enemyCollider);
        }

        // Destroy bullet after some time
        Destroy(bullet, 5f);
    }
}


}
