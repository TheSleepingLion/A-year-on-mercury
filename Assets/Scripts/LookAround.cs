using UnityEngine;
using UnityEngine.InputSystem;

public class LookAround : MonoBehaviour
{
    public GameObject player;

    // References to our actions in our action map
    public InputActionReference lookActionReference;

    private float verticalRotation = 0f; // between -90 and 90 degrees

    public float sensitivity = 1f; // Sensitivity multiplier for mouse movement

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Lock the cursor to the center of the screen and make it invisible
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        // Gets the change in mouse position since last frame
        Vector2 mouseDelta = lookActionReference.action.ReadValue<Vector2>();
        Debug.Log("Mouse Delta: " + mouseDelta);

        // Rotate horizontally
        player.transform.Rotate(Vector3.up, mouseDelta.x * sensitivity);

        // We keep track of the absolute rotation value so that we can clamp it
        verticalRotation -= mouseDelta.y * sensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        gameObject.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }



}
