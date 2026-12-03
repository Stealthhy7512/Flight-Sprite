using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player : MonoBehaviour
{
    [FormerlySerializedAs("_thrustForce")] [SerializeField] private float thrustForce = 20f;
    [FormerlySerializedAs("_maxSpeed")] [SerializeField] private float maxSpeed = 15f;

    [SerializeField] private Laser laserPrefab;
    [SerializeField] private Transform blaster;

    private Animator _animator;
    private static readonly int IsThrustingHash = Animator.StringToHash("isThrusting"); 
    
    private Camera _mainCam;
    private Rigidbody2D _rb;
    private Vector2 _thrustDir;
    private bool _isThrusting;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _mainCam = Camera.main;

        if (_animator == null) {
            _animator = GetComponentInChildren<Animator>();
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (Mouse.current == null) {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) {
            Instantiate(laserPrefab, blaster.position, blaster.rotation);
        }
        
        _animator.SetBool(IsThrustingHash, _isThrusting);
        
        _isThrusting = Mouse.current.leftButton.isPressed;
        if (!_isThrusting) {
            return;
        }
        
        var screenPos = Mouse.current.position.value;
        Vector2 worldPos = _mainCam.ScreenToWorldPoint(screenPos);

        _thrustDir = (worldPos - _rb.position).normalized;
    }

    private void FixedUpdate()
    {
        if (_isThrusting) {
            _rb.angularVelocity = 0f;
            transform.up = _thrustDir;
            _rb.AddForce(_thrustDir * thrustForce);
        }
        _rb.linearVelocity = Vector2.ClampMagnitude(_rb.linearVelocity, maxSpeed);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.TryGetComponent<Asteroid>(out _)) {
            Destroy(gameObject);
        }
    }
}
