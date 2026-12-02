using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Player : MonoBehaviour
{
    [FormerlySerializedAs("_thrustForce")] [SerializeField] private float thrustForce = 20f;
    [FormerlySerializedAs("_maxSpeed")] [SerializeField] private float maxSpeed = 15f;

    private Animator _animator;
    private static readonly int IsMovingHash = Animator.StringToHash("isMoving"); 
    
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
        
        // TODO: remove unnecessary animation condition
        var isMoving = _isThrusting;
        _animator.SetBool(IsMovingHash, isMoving);
        
        _isThrusting = Mouse.current.leftButton.isPressed;
        if (!_isThrusting) {
            return;
        }
        
        Vector2 screenPos = Mouse.current.position.value;
        Vector2 worldPos = _mainCam.ScreenToWorldPoint(screenPos);

        _thrustDir = (worldPos - _rb.position).normalized;
    }

    private void FixedUpdate()
    {
        if (_isThrusting) {
            transform.up = _thrustDir;
            _rb.AddForce(_thrustDir * thrustForce);
        }
        _rb.linearVelocity = Vector2.ClampMagnitude(_rb.linearVelocity, maxSpeed);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
