using UnityEngine;
using UnityEngine.InputSystem;

public class HandleCamera : MonoBehaviour
{
    //public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void LookHorizontal(InputAction.CallbackContext context)
    {
        var lookDirection = context.ReadValue<float>();
        transform.Rotate(0, lookDirection / 2, 0);
    }
    
    // public void LookVertical(InputAction.CallbackContext context)
    // {
    //     var lookDirection = context.ReadValue<float>();
    //     cam.transform.Rotate(0, 0, lookDirection / 2);
    // }
}
