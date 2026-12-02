
using UnityEngine;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 2.0f;

    [SerializeField] private float minSpeed = 75f;
    [SerializeField] private float maxSpeed = 500f;

    [SerializeField] private float maxSpinSpeed = 10f;
    
    private Rigidbody2D _rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        var randomSize = Random.Range(minSize, maxSize);
        
        var scale = transform.localScale;
        transform.localScale = new Vector3(
            scale.x * randomSize, 
            scale.y * randomSize, 
            scale.z * randomSize
            );
        
        var randomDir = Random.insideUnitCircle;
        var randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize; // larger objects are heavier
        
        _rb = GetComponent<Rigidbody2D>();
        _rb.AddForce(randomDir * randomSpeed);

        var randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        _rb.AddTorque(randomTorque);
    }

    // Update is called once per frame
    private void Update()
    {
        
    }
}
