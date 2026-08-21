using UnityEngine;

public class LatLongPositionerScript : MonoBehaviour
{
    public Transform mercury;
    private float hoverRadius = 0.667f;

    public float latitude;
    public float longitude;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PositionCapsule();
        PointTowardsMercuryCentre();
    }

    // Use latitude and longitude to position capsule
    private void PositionCapsule()
    {
        
    }

    // Use new position to affect rotation
    private void PointTowardsMercuryCentre()
    {
        // Get the direction vector from the centre of the capsule to the centre of mercury
        Vector3 direction = transform.position - mercury.position;
        transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f); // Ooo fancy quaternions
    }



}
