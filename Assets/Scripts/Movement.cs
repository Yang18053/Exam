using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class Movement : MonoBehaviour
{
    private float _horizontalDirection;
    private float _verticalDirection;
    public float speed = 10f;
    private Animator _animator;
    private Rigidbody _rigidbody;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
    }
    
    void FixedUpdate()
    {
        Vector3 moveDirection = new Vector3(_horizontalDirection * (speed * Time.deltaTime), 0,
            _verticalDirection * (speed * Time.deltaTime));
        transform.Translate(moveDirection);
        
        _animator.SetFloat("Speed", moveDirection.magnitude/Time.deltaTime);
    }

    public void Move(InputAction.CallbackContext context)
    {
        var moveDirection = context.ReadValue<Vector2>();
        Debug.Log(moveDirection);
        _horizontalDirection = moveDirection.x;
        _verticalDirection = moveDirection.y;
    }


    public void QuitGame(InputAction.CallbackContext context)
    {
        Application.Quit();
    }
}