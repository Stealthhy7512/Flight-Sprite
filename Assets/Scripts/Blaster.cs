using UnityEngine;

public class Blaster : MonoBehaviour
{
    [SerializeField] private Laser laserPrefab;
    [SerializeField, Min(0.1f)] private float fireRate = 4f; // shots per second

    private float _nextFireTime;

    public void TryFire()
    {
        if (Time.time < _nextFireTime) {
            return;
        }

        _nextFireTime = Time.time + 1f / fireRate;
        Instantiate(laserPrefab, transform.position, transform.rotation);
    }
}
