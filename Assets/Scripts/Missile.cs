using UnityEngine;

public class Missile : MonoBehaviour
{
    public float speed = 50f;
    public float lifeTime = 5f;
    public GameObject explosionEffect;
    public ParticleSystem muzzleFlash;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

        // Add forward force when spawned
        rb.AddForce(transform.forward * speed, ForceMode.VelocityChange);

        // Destroy after lifetime
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Missile hit: " + collision.gameObject.name);

        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        // Check if the target has Health component
        Health targetHealth = collision.gameObject.GetComponent<Health>();
        if (targetHealth != null)
        {
            targetHealth.TakeDamage(50); // missiles deal 50 damage
        }

        Destroy(gameObject); // always destroy missile
    }
void Shoot()
{
    muzzleFlash.Play(); // Play effect when firing
    // existing code to instantiate bullet/missile...
}

}
