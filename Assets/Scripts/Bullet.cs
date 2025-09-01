using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 10;
    public GameObject hitEffect;
    void OnCollisionEnter(Collision collision)
    {
        if (hitEffect != null)
    {
        Instantiate(hitEffect, transform.position, Quaternion.identity);
    }
        Debug.Log("Bullet hit: " + collision.gameObject.name);
        
        if (collision.gameObject.CompareTag("Drone"))
        {
            Health targetHealth = collision.gameObject.GetComponent<Health>();

            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}
