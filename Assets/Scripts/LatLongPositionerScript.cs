using UnityEngine;

public class LatLongPositionerScript : MonoBehaviour
{
    public GameObject Sun;
    public Transform mercury;
    private float hoverRadius = 0.667f;

    public float latitude;
    public float longitude;

    // These values are the Sun's position in the sky relative to this point on Mercury.
    // 0° altitude means the Sun is exactly on the horizon.
    // A positive altitude is above the horizon; negative means below it.
    // Azimuth is measured clockwise from north in degrees.
    // 0° = north, 90° = east, 180° = south, 270° = west.
    public float sunAltitude;

    
    public float sunAzimuth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PositionCapsule();
        PointTowardsMercuryCentre();
        GetSunAngle();
    }

    // Use latitude and longitude to position capsule
    private void PositionCapsule()
    {
        transform.localPosition = transform.localPosition.normalized * hoverRadius;
    }

    // Use new position to affect rotation
    private void PointTowardsMercuryCentre()
    {
        // Get the direction vector from the centre of the capsule to the centre of mercury
        Vector3 direction = transform.position - mercury.position;
        transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f); // Ooo fancy quaternions
    }

    private void GetSunAngle()
    {
        // We can think of this capsule as being a point on a spherical planet.
        // The normal vector points away from the centre of the planet, which is the local
        // "up" direction for the surface. That tells us which way the sky is above this point.
        Vector3 normalVector = (transform.position - mercury.position).normalized;

        // This is the vector from the surface point to the Sun.
        // If we want to know where the Sun appears in the sky, we must compare this direction
        // against the surface normal.
        Vector3 sunVector = Sun.transform.position - transform.position;
        Vector3 sunDirection = sunVector.normalized;

        // The altitude is the angle above the horizon.
        // Imagine a flat plane tangent to the surface at this point. The local horizon is that plane.
        // The "up" direction is the surface normal. If the sun is straight overhead, the sun direction
        // and the normal align. If the sun is on the horizon, they are perpendicular.
        //
        // Vector3.Dot(a, b) gives the cosine of the angle between the two vectors.
        // So: dot = cos(angle)
        // Then: angle = arcsin(dot) if we are using the normal and the ray toward the sun.
        //
        // A little caution: this formula only works if we interpret the angle as the angle between
        // the surface normal and the sun direction. That makes the altitude calculation easy and clear.
        float altitudeRadians = Mathf.Asin(Mathf.Clamp(Vector3.Dot(normalVector, sunDirection), -1f, 1f));
        sunAltitude = Mathf.Rad2Deg * altitudeRadians;

        // We now compute the azimuth, which is the compass direction around the horizon.
        // A standard astronomy convention is: 0° = north, 90° = east, 180° = south, 270° = west.
        //
        // To do this, we construct a local basis at this point:
        // - up: the surface normal
        // - east: a horizontal direction pointing east
        // - north: a horizontal direction pointing north
        //
        // We then project the Sun direction onto the local horizontal plane (the tangent plane).
        // The remaining vector tells us which direction on the horizon the Sun is in.
        Vector3 up = normalVector; 

        // Create a local east vector. We use a world-space reference axis (Vector3.up) and cross it with
        // the local up vector. This gives a vector perpendicular to both. That is the direction of east
        // relative to this point on the planet.
        Vector3 east = Vector3.Cross(Vector3.up, up);  //Todo: vector3.up should be replaced with some vector that points norrth along the planet. Can easily be implemented with a GameObject

        // If the point is exactly at the north or south pole, the cross product becomes zero because
        // Vector3.up and the up vector are parallel. In that case, use the x-axis as a fallback.
        if (east.sqrMagnitude < 0.0001f)
        {
            east = Vector3.Cross(Vector3.right, up);
        }
        east = east.normalized;

        // North is 90° to the east on the tangent plane. Since we are working in a right-handed system,
        // we can get north by taking a cross product of up and east.
        Vector3 north = Vector3.Cross(up, east).normalized;

        // Project the sun direction onto the tangent plane. A vector can be split into parts:
        // entire vector = component along up + component along the horizon.
        // We want the horizontal component only, because azimuth is measured around the horizon.
        Vector3 sunOnHorizon = sunDirection - Vector3.Project(sunDirection, up);

        // Now decompose that horizontal direction into east and north components.
        float eastComponent = Vector3.Dot(sunOnHorizon, east);
        float northComponent = Vector3.Dot(sunOnHorizon, north);

        // atan2(y, x) is extremely useful here. It tells us the angle from the x-axis to the vector.
        // If we set x = northComponent and y = eastComponent, then the angle is measured from north
        // toward east, which matches the astronomy convention for azimuth.
        float azimuthRadians = Mathf.Atan2(eastComponent, northComponent);
        float azimuthDegrees = Mathf.Rad2Deg * azimuthRadians;

        // Atan2 returns a signed angle in the range [-180°, 180°]. We want a compass heading in the
        // range [0°, 360°), so if it is negative, add 360°.
        if (azimuthDegrees < 0f)
        {
            azimuthDegrees += 360f;
        }

        sunAzimuth = azimuthDegrees;


        // The sunVector magnitude is still available if you want to know how far away the Sun is.
        // That can be useful later for calculating apparent angular size, atmospheric scattering, etc.
        // float sunDistance = sunVector.magnitude;


    }

}
