using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float lifetime = 3f;

    private void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = (Vector2)transform.up * projectileSpeed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Asteroid>(out var asteroid)) {
            Destroy(gameObject);
            asteroid.Explode();
        }
        if (other.CompareTag("Border")) {
            Destroy(gameObject);
        }
    }
}
