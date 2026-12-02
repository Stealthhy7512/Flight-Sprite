using UnityEngine;
using UnityEngine.Serialization;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 2.0f;

    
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
    }

    // Update is called once per frame
    private void Update()
    {
        
    }
}
