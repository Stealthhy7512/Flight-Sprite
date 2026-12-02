using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private Sprite[] asteroidSprites;
    [SerializeField] private Gradient colorPalette;

    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 2.0f;

    [SerializeField] private float minSpeed = 75f;
    [SerializeField] private float maxSpeed = 500f;

    [SerializeField] private float maxSpinSpeed = 10f;
    
    private Rigidbody2D _rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        ApplyRandomSprite();
        ApplyRandomColor();
        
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
    
    private void ApplyRandomSprite()
    {
        if (asteroidSprites == null || asteroidSprites.Length == 0) {
            return;
        }
        
        var chosenSprite = asteroidSprites[Random.Range(0, asteroidSprites.Length)];
        GetComponent<SpriteRenderer>().sprite = chosenSprite;

        if (TryGetComponent<PolygonCollider2D>(out var poly)) {
            var shapeCount = chosenSprite.GetPhysicsShapeCount();
            poly.pathCount = shapeCount;
            var path = new List<Vector2>();
            for (var i = 0; i < shapeCount; i++) {
                path.Clear();
                chosenSprite.GetPhysicsShape(i, path);
                poly.SetPath(i, path);
            }
        }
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
                new GradientColorKey(new Color(0.48f, 0.49f, 0.51f), 0.00f), // slate grey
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
