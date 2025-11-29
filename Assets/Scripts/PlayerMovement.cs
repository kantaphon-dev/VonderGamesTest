using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float _moveSpeed = 5f;
    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private bool _facingRight = true;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        if (_rb != null)
        {
            _rb.velocity = _moveInput * _moveSpeed;
        }

        if (_moveInput.x < 0 && _facingRight) 
        {
            Flip();
        }
        else if (_moveInput.x > 0 && !_facingRight) 
        {
            Flip();
        }
    
    }

    private void Flip()
    {
        _facingRight = !_facingRight;
        transform.Rotate(0f, 180f, 0f);
    }

    public void Move(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }
}
