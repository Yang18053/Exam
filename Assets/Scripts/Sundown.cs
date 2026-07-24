using System;
using UnityEngine;

public class Sundown : MonoBehaviour
{
    public Vector3 targetAngle = new Vector3(0f, 0f, 0f);

    private Vector3 _currentAngle;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentAngle = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        _currentAngle = new Vector3(
            Mathf.LerpAngle(_currentAngle.x, targetAngle.x, 0.001f),
            Mathf.LerpAngle(_currentAngle.y, targetAngle.y, 0.001f),
            Mathf.LerpAngle(_currentAngle.z, targetAngle.z, 0.001f));

        transform.eulerAngles = _currentAngle;
    }
}
