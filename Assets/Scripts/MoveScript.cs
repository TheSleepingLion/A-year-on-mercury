using UnityEngine;
using UnityEngine.InputSystem;

public class MoveScript : MonoBehaviour
{

    public InputActionReference moveActionReference;
    public CharacterController characterController;

    private Vector2 moveDirection;
    public float moveSpeed = 5f;
    // Update is called once per frame
    void Update()
    {
        // Get the movement input from the Input System
        moveDirection = moveActionReference.action.ReadValue<Vector2>();
        Vector3 moveAmount = transform.right * moveDirection.x + transform.forward * moveDirection.y;
        moveAmount *= moveSpeed * Time.deltaTime;
        characterController.Move(moveAmount);
    }
    
    

    
}
