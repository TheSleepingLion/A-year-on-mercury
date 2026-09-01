using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Rigidbody rigidbody;
    public float moveSpeed;
    private Vector2 moveDirection;
    public InputActionReference move;
    public InputActionReference look;
    



    // Update is called once per frame
    void Update()
    {
        moveDirection = move.action.ReadValue<Vector2>();
        LookUpdate();
    }
    void FixedUpdate()
    {
        rigidbody.linearVelocity = new Vector3(moveDirection.x * moveSpeed, 0, moveDirection.y * moveSpeed);  
    }


    // We are calling this xRotation because we rotate around the x axis to look up
    float xRotation = 0f;
    void LookUpdate()
    {
        // get the change in mouse position from the input system
        Vector2 mouseLook = look.action.ReadValue<Vector2>();
        // Debug.Log(mouseLook);

        // Look horizontally
        
        

        xRotation -= mouseLook.y * mouseSensitivity;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseLook.x * mouseSensitivity);
        
    }   
}
