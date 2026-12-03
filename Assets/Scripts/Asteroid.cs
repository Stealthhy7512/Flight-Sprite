using UnityEngine;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private Gradient colorPalette;

    [SerializeField] private GameObject[] explosionPrefabs;

    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 2.0f;

    [SerializeField] private float minSpeed = 75f;
    [SerializeField] private float maxSpeed = 500f;

    [SerializeField] private float maxSpinSpeed = 10f;
    
    private Rigidbody2D _rb;
    private float _size;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        ApplyRandomColor();
        
        _size = Random.Range(minSize, maxSize);
        
        var scale = transform.localScale;
        transform.localScale = new Vector3(
            scale.x * _size, 
            scale.y * _size, 
            scale.z * _size
            );
        
        var randomDir = Random.insideUnitCircle;
        var randomSpeed = Random.Range(minSpeed, maxSpeed) / _size; // larger objects are heavier
        
        _rb = GetComponent<Rigidbody2D>();
        _rb.AddForce(randomDir * randomSpeed);

        var randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        _rb.AddTorque(randomTorque);
    }

    public void Explode()
    {
        var t = Mathf.InverseLerp(minSize, maxSize, _size);
        var prefab = t switch
        {
            < 0.33f => explosionPrefabs[0],
            < 0.66f => explosionPrefabs[1],
            _ => explosionPrefabs[2]
        };
        Instantiate(prefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    
    private void Reset()
    {
        ApplyDefaultAsteroidPalette();
    }

    [ContextMenu("Apply Default Asteroid Palette")]
    private void ApplyDefaultAsteroidPalette()
    {
        colorPalette = CreateDefaultColorPalette();
    }

    private void ApplyRandomColor()
    {
        var palette = colorPalette ?? CreateDefaultColorPalette();

        if (TryGetComponent<SpriteRenderer>(out var sr)) {
            sr.color = palette.Evaluate(Random.value);
        }
    }

    private static Gradient CreateDefaultColorPalette()
    {
        var gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.48f, 0.49f, 0.51f), 0.00f), // slate gray
                new GradientColorKey(new Color(0.66f, 0.61f, 0.49f), 0.25f), // warm sandstone
                new GradientColorKey(new Color(0.56f, 0.42f, 0.34f), 0.50f), // rusty iron
                new GradientColorKey(new Color(0.62f, 0.62f, 0.33f), 0.75f), // dusty ochre
                new GradientColorKey(new Color(0.75f, 0.72f, 0.67f), 1.00f), // pale limestone
            },
            new[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f),
            }
        );
        return gradient;
    }
}
