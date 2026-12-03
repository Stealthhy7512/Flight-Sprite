using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float lifetime = 3f;

    private void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = (Vector2)transform.up * projectileSpeed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Asteroid>(out Asteroid asteroid)) {
            Destroy(gameObject);
            Destroy(asteroid.gameObject);
        }
        if (other.CompareTag("Border")) {
            Destroy(gameObject);
        }
    }
}
